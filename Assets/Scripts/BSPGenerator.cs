/*
 * BSPGenerator.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Builds the procedural labyrinth using binary space partitioning, connected room openings, ramps, and lights.
 */

using System;
using System.Collections.Generic;
using UnityEngine;

public class BSPGenerator : MonoBehaviour {
    public Transform player;

    [Header("Generated Spawn")]
    [Tooltip("Marker moved to the retained room whose center has the greatest X + Y + Z sum.")]
    public Transform spawn;

    [Header("Bounds")]
    [Tooltip("Minimum corner in generator-local space; the object's transform places the building in the world.")]
    public Vector3 boundsMin = Vector3.zero;
    public Vector3 boundsMax = new Vector3(200f, 100f, 200f);

    [Header("Hollow Building Shape")]
    // Fractions of each bounds dimension, not world-unit distances. Tests use room centers.
    public float outerRemoveBorder = 0.1f;
    public float innerRemoveBorder = 0.4f;

    [Header("Minimum Region Dimensions")]
    [Min(0.01f)] public float minWidth = 10f;
    [Min(0.01f)] public float minHeight = 5f;
    [Min(0.01f)] public float minDepth = 10f;

    [Header("Region Activation (Optimization)")]
    public float activationDist2 = 100f;
    public float updateInterval = 0.5f;
    private float timer;
    private Region curRegion;

    [Header("Adjacency")]
    [Min(0f)] public float adjacencyEpsilon = 0.001f;
    [Min(0f)] public float minFaceOverlap = 3f;

    [Header("Walls and Openings")]
    [Min(0f)] public float shrinkageBorder = 0;
    [Min(0.01f)] public float wallThickness = 0.2f;
    public Vector2 openingSize = new Vector2(2f, 2f);
    public float probCenterOpening = 0.5f;
    // Generation tries placing objects by cell
    public float placeCellSize = 3f;
    
    [Header("Ramps")]
    public float rampLength = 2f;
    public float minRampHeight = 0.5f;

    [Header("Randomness")]
    [Tooltip("Seeds both random generators so the same settings reproduce the room layout.")]
    public int seed = 42;
    [Tooltip("Fraction used only by RemoveRegionsRandom; the current Generate path uses ring removal instead.")]
    public float removePercent = 0.4f;

    [Header("Materials")]
    public Material rampMaterial;
    public Material doorMaterial;
    public List<Material> wallMaterials;
    public List<Material> floorMaterials;
    [Header("Surface Physics")]
    public PhysicMaterial rampPhysicMaterial;
    public PhysicMaterial wallPhysicMaterial;
    [Header("Texture Tiling")]
    [Tooltip("World units per texture repeat; must be nonzero.")]
    public float textureScale = 10.0f;

    [Header("Lights")]
    public GameObject roomLightPrefab;
    public GameObject coreLightPrefab;

    [Header("Puzzle Stand")]
    public GameObject puzzlePrefab;
    public GameObject turretPrefab;

    [Serializable]
    public class Region {
        public int Ind;
        [Header("Local Bounds")]
        public Vector3 Min, Max, MinExt, MaxExt, MinInt, MaxInt;
        [Header("Room Materials")]
        public Material FloorMat;
        public Material WallMat;
        [Header("Faces")]
        public List<Face> MinFaces, MaxFaces;
        // Turrets generated in the room
        public List<EnemyFSM> Turrets;
        // Puzzle activator for this room
        public PuzzleActivator Puzzle;
        // All walls, doors, ramps, ladders in region
        public List<GameObject> Objs;
        // Whether or not scripts / colliders in Region are active (for optimization)
        public bool Active;

        public Region(Vector3 min, Vector3 max, float shrinkageBorder, float wallThickness) {
            Ind = -1;
            Min = min;
            Max = max;
            MinExt = min + shrinkageBorder * Vector3.one;
            MaxExt = max - shrinkageBorder * Vector3.one;
            MinInt = min + wallThickness * Vector3.one;
            MaxInt = max - wallThickness * Vector3.one;
            
            FloorMat = new Material(Shader.Find("Standard"));
            WallMat = new Material(Shader.Find("Standard"));
            MinFaces = new List<Face>();
            MaxFaces = new List<Face>();
            Turrets = new List<EnemyFSM>();
            Puzzle = null;
            Objs = new List<GameObject>();
            Active = true;
        }

        public Vector3 Size => Max - Min;
        public Vector3 Center => (Min + Max) * 0.5f;
    }

    [Serializable]
    public class Face {
        public int Region;
        public int Axis;
        public int Dir; // Either -1 or +1
        public float PlaneCoordinate;
        public List<Edge> Edges;
        // Rectangle areas that are covered on the face. Tracked to prevent generating overlapping structures
        public List<Rect> Covered;
        
        public Face(int region, int axis, float planeCoordinate, int dir) {
            Region = region;
            Axis = axis;
            PlaneCoordinate = planeCoordinate;
            Dir = dir;
            Edges = new List<Edge>();
            Covered = new List<Rect>();
        }
    }

    [Serializable]
    public class Edge {
        [Header("Connected Room Indices")]
        public int RegionA;
        public int RegionB;

        [Header("Shared Face")]
        // 0 = X-normal face, 1 = Y-normal face, 2 = Z-normal face.
        public int Axis;
        public float PlaneCoordinate;

        // Only the two coordinates lying in the face are relevant.
        public Vector3 OverlapMin;
        public Vector3 OverlapMax;
        [Header("Doorway Bounds")]
        public Vector3 OpeningMin;
        public Vector3 OpeningMax;

        // Reference to door for this edge. Set to null if door is
        // already open (from puzzle being solved).
        public GameObject Door;

        public Edge(int a, int b, int axis, float plane, Vector3 overlapMin, 
                Vector3 overlapMax, Vector3 openingMin, Vector3 openingMax) {
            RegionA = a;
            RegionB = b;
            Axis = axis;
            PlaneCoordinate = plane;
            OverlapMin = overlapMin;
            OverlapMax = overlapMax;
            OpeningMin = openingMin;
            OpeningMax = openingMax;
            Door = null;
        }
    }

    private enum SplitAxis { X, Y, Z }

    private int regionCount;
    private List<Region> leafRegions = new List<Region>();
    private List<Edge> edges = new List<Edge>();
    // roomAdjacency[i] stores a list of (j, e), indicating edges[e] goes from i -> j
    private List<List<(int, int)>> roomAdjacency = new List<List<(int, int)>>();
    // Stores whether each region was removed during removal phase
    private List<bool> removed;

    private System.Random layoutRandom;
    private Transform generatedRoot;

    private void Awake() {
        // Geometry is generated in Awake, before GameManager.Start reads the spawn marker.
        UnityEngine.Random.InitState(seed);
        layoutRandom = new System.Random(seed);
        Generate();
    }

    public void Generate() {
        // Use BSP to generate irregularly shaped rectangular rooms
        SplitRecursively(new Region(boundsMin, boundsMax, shrinkageBorder, wallThickness));
        regionCount = leafRegions.Count;

        removed = new List<bool>();
        for (int i = 0; i < regionCount; i++) {
            removed.Add(false);
        }
        
        // Hollow out center and remove outer ring or regions
        Vector3 outerMin = boundsMin + (boundsMax - boundsMin) * outerRemoveBorder;
        Vector3 outerMax = boundsMin + (boundsMax - boundsMin) * (1 - outerRemoveBorder);
        Vector3 innerMin = boundsMin + (boundsMax - boundsMin) * innerRemoveBorder;
        Vector3 innerMax = boundsMin + (boundsMax - boundsMin) * (1 - innerRemoveBorder);
        RemoveRegionsRing(outerMin, outerMax, innerMin, innerMax);

        CreateFaces();
        // Create graph, where edges connect rooms that share a face
        BuildAdjacencyGraph();

        // Generate rooms forming the labryinth
        GenerateRooms();

        // Deactivate all rooms (only load in nearby)
        foreach (Region region in leafRegions) {
            SetGameplayActive(region, false);
        }

        // Add central light (killswitch at the center of the data center)
        GameObject coreLight = Instantiate(coreLightPrefab);
        coreLight.transform.SetParent(generatedRoot, false);
        coreLight.transform.localPosition = (boundsMin + boundsMax) * 0.5f;

        // Pick the far positive corner by center-coordinate sum, then convert that
        // local room center into world space for GameManager's spawn marker.
        Region corner = leafRegions[0];
        for (int i = 1; i < leafRegions.Count; i++) {
            Region cur = leafRegions[i];
            float curVal = cur.Center[0] + cur.Center[1] + cur.Center[2];
            float prvVal = corner.Center[0] + corner.Center[1] + corner.Center[2];
            if (curVal > prvVal) {
                corner = cur;
            }
        }
        Vector3 spawnPoint = corner.Center;
        spawnPoint[2] -= 10;
        spawn.position = generatedRoot.TransformPoint(spawnPoint);

        // Set current room as spawn room
        curRegion = corner;
        SetCurRegionActive();
    }

    // Depth first search to check connectivity
    private void VisitConnectedRooms(int cur, bool[] vis) {
        if (vis[cur] || removed[cur]) {
            return;
        }
        vis[cur] = true;
        for (int i = 0; i < roomAdjacency[cur].Count; i++) {
            int to = roomAdjacency[cur][i].Item1;
            VisitConnectedRooms(to, vis);
        }
    }

    // Returns true if graph is connected
    private bool IsConnected() {
        bool[] vis = new bool[regionCount];
        for (int i = 0; i < regionCount; i++) {
            if (!vis[i]) {
                VisitConnectedRooms(i, vis);
                break;
            }
        }
        for (int i = 0; i < regionCount; i++) {
            if (!removed[i] && !vis[i]) {
                return false;
            }
        }
        return true;
    }

    private bool IsInsideBounds(Vector3 p, Vector3 boxMin, Vector3 boxMax) {
        return (p.x >= boxMin.x && p.y >= boxMin.y && p.z >= boxMin.z) && 
                (p.x <= boxMax.x && p.y <= boxMax.y && p.z <= boxMax.z);
    } 

    // Leaves a rectangular "ring" of regions, hollowing out the center and border
    private void RemoveRegionsRing(Vector3 outerMin, Vector3 outerMax, Vector3 innerMin, Vector3 innerMax) {
        for (int i = 0; i < regionCount; i++) {
            if (IsInsideBounds(leafRegions[i].Center, innerMin, innerMax) || !IsInsideBounds(leafRegions[i].Center, outerMin, outerMax)) {
                removed[i] = true;
            }
        }
        CompressGraph();
    }

    private void CompressGraph() {
        // Removing rooms changes list indices. Rebuild edges and adjacency with the
        // same old-to-new mappings so no connection points at the wrong room.
        // Map old vertex IDs to new vertex IDs. -1 means the vertex was removed.
        int[] vertexMap = new int[regionCount];
        int newN = 0;
        for (int i = 0; i < regionCount; i++) {
            vertexMap[i] = (removed[i] ? -1 : newN++);
        }

        // Map old edge IDs to new edge IDs. -1 means the edge was removed.
        int[] edgeMap = new int[edges.Count];
        int newEdgeCount = 0;
        for (int i = 0; i < edges.Count; i++) {
            Edge e = edges[i];
            if (vertexMap[e.RegionA] == -1 || vertexMap[e.RegionB] == -1) {
                edgeMap[i] = -1;
            } else {
                edgeMap[i] = newEdgeCount++;
            }
        }

        // Rebuild regions using the new vertex IDs.
        List<Region> newRegions = new List<Region>(newN);
        for (int i = 0; i < regionCount; i++) {
            if (vertexMap[i] != -1) {
                leafRegions[i].Ind = newRegions.Count;
                newRegions.Add(leafRegions[i]);
            }
        }

        // Rebuild edges, updating endpoint IDs.
        List<Edge> newEdges = new List<Edge>(newEdgeCount);
        for (int i = 0; i < edges.Count; i++) {
            if (edgeMap[i] == -1) {
                continue;
            }
            Edge e = edges[i];
            e.RegionA = vertexMap[e.RegionA];
            e.RegionB = vertexMap[e.RegionB];
            newEdges.Add(e);
        }

        // Rebuild adjacency lists, updating both vertex and edge IDs.
        List<List<(int, int)>> newAdjList = new List<List<(int, int)>>(newN);
        for (int i = 0; i < newN; i++) {
            newAdjList.Add(new List<(int, int)>());
        }
        for (int oldU = 0; oldU < regionCount; oldU++) {
            int newU = vertexMap[oldU];
            if (newU == -1) {
                continue;
            }
            foreach ((int oldV, int oldE) in roomAdjacency[oldU]) {
                int newV = vertexMap[oldV];
                int newE = edgeMap[oldE];
                if (newV != -1 && newE != -1) {
                    newAdjList[newU].Add((newV, newE));
                }
            }
        }

        // Replace the old graph.
        regionCount = newN;
        leafRegions = newRegions;
        edges = newEdges;
        roomAdjacency = newAdjList;

        // All remaining vertices are now retained.
        removed = new List<bool>(regionCount);
        for (int i = 0; i < regionCount; i++) {
            removed.Add(false);
        }
    }

    // BSP generation
    private void SplitRecursively(Region region) {
        List<SplitAxis> available = new List<SplitAxis>();
        Vector3 size = region.Size;

        // Find which axes can be split (after split no dimension should go below min thresholds)
        if (size.x >= 2f * minWidth) available.Add(SplitAxis.X);
        if (size.y >= 2f * minHeight) available.Add(SplitAxis.Y);
        if (size.z >= 2f * minDepth) available.Add(SplitAxis.Z);

        // No splits left means this is a final leaf region
        if (available.Count == 0) {
            // Randomly pick floor and wall materials
            region.FloorMat = floorMaterials[layoutRandom.Next(floorMaterials.Count)];
            region.WallMat = wallMaterials[layoutRandom.Next(wallMaterials.Count)];
            region.Ind = leafRegions.Count;
            leafRegions.Add(region);
            roomAdjacency.Add(new List<(int, int)>());
            return;
        }
        Split(region, available[layoutRandom.Next(available.Count)], out Region first, out Region second);

        SplitRecursively(first);
        SplitRecursively(second);
    }

    // Splits one region along specified axis. Split coordinate chosen uniform at random within valid range
    private void Split(Region region, SplitAxis axis, out Region first, out Region second) {
        int i = (int)axis;
        float minLength = i == 0 ? minWidth : i == 1 ? minHeight : minDepth;

        Vector3 min = region.Min;
        Vector3 max = region.Max;
        // The min and max coordinate values we are allowed to split on (ensuring that both regions
        // do not go below min room length along the coordinate)
        float splitMin = min[i] + minLength;
        float splitMax = max[i] - minLength;
        float splitPosition = splitMin + (float) layoutRandom.NextDouble() * (splitMax - splitMin);

        Vector3 firstMax = max;
        Vector3 secondMin = min;
        firstMax[i] = splitPosition;
        secondMin[i] = splitPosition;

        first = new Region(min, firstMax, shrinkageBorder, wallThickness);
        second = new Region(secondMin, max, shrinkageBorder, wallThickness);
    }

    // Returns the two axes lying in a face, in ascending order.
    private static void GetFaceAxes(int axis, out int u, out int v) {
        u = axis == 0 ? 1 : 0;
        v = axis == 2 ? 1 : 2;
    }

    private static bool ApproximatelyEqual(float a, float b, float epsilon) {
        return Mathf.Abs(a - b) <= epsilon;
    }

    // Create graph where each region is a node, and edges connect regions that touch on a face
    private void BuildAdjacencyGraph() {
        for (int i = 0; i < leafRegions.Count; i++) {
            for (int j = i + 1; j < leafRegions.Count; j++) {
                if (TryCreateEdge(i, j, out Edge edge)) {
                    roomAdjacency[i].Add((j, edges.Count));
                    roomAdjacency[j].Add((i, edges.Count));
                    edges.Add(edge);
                }
            }
        }
    }

    private void GenPlacementLocs(float uMin, float uMax, float vMin, float vMax, List<(float, float)> locs) {
        // Generate positions spaced out by placeCellSize
        int uCnt = Mathf.FloorToInt((uMax - uMin) / placeCellSize);
        int vCnt = Mathf.FloorToInt((vMax - vMin) / placeCellSize);
        for (int i = 1; i < uCnt; i++) {
            for (int j = 1; j < vCnt; j++) {
                locs.Add((i * placeCellSize + uMin, j * placeCellSize + vMin));
            }
        }
    }

    private void ShuffleLocs(List<(float, float)> locs) {
        // Shuffle randomly
        for (int i = 1; i < locs.Count; i++) {
            int j = layoutRandom.Next(i + 1); // Random integer in [0, i]
            (locs[i], locs[j]) = (locs[j], locs[i]);
        }
    }

    // Create Face objects for each room
    private void CreateFaces() {
        for (int i = 0; i < leafRegions.Count; i++) {
            Region region = leafRegions[i];
            for (int axis = 0; axis < 3; axis++) {
                // Create Face objects for each region
                Face minFace = new Face(i, axis, region.Min[axis], -1);
                Face maxFace = new Face(i, axis, region.Max[axis], 1);
                region.MinFaces.Add(minFace);
                region.MaxFaces.Add(maxFace);
            }
        }
    }

    // Tries to create an edge between regions a and b. An edge can be created if the two regions
    // share a face and the overlapping region on that face is larger than a fixed minimum.
    private bool TryCreateEdge(int indexA, int indexB, out Edge edge) {
        Region a = leafRegions[indexA];
        Region b = leafRegions[indexB];
        edge = default;

        for (int axis = 0; axis < 3; axis++) {
            // To share a face, the max of one region must match with the min of the other region
            // on some axis.
            bool aBeforeB = ApproximatelyEqual(a.Max[axis], b.Min[axis], adjacencyEpsilon);
            bool bBeforeA = ApproximatelyEqual(b.Max[axis], a.Min[axis], adjacencyEpsilon);

            if (!aBeforeB && !bBeforeA) continue;

            Face aFace = (aBeforeB ? a.MaxFaces[axis] : a.MinFaces[axis]);
            Face bFace = (aBeforeB ? b.MinFaces[axis] : b.MaxFaces[axis]);

            float plane = aBeforeB ? (a.Max[axis] + b.Min[axis]) * 0.5f : (b.Max[axis] + a.Min[axis]) * 0.5f;
            GetFaceAxes(axis, out int u, out int v);

            // Need to account for shrinkage border and wall thickness by using interior face regions.
            float uMin = Mathf.Max(a.MinInt[u], b.MinInt[u]);
            float uMax = Mathf.Min(a.MaxInt[u], b.MaxInt[u]);
            float vMin = Mathf.Max(a.MinInt[v], b.MinInt[v]);
            float vMax = Mathf.Min(a.MaxInt[v], b.MaxInt[v]);

            if (uMax - uMin < minFaceOverlap || vMax - vMin < minFaceOverlap) {
                continue;
            }

            Vector3 overlapMin = Vector3.zero;
            Vector3 overlapMax = Vector3.zero;
            overlapMin[u] = uMin;
            overlapMin[v] = vMin;
            overlapMax[u] = uMax;
            overlapMax[v] = vMax;

            // Clamp requested opening dimensions to the overlap.
            float holeU = Mathf.Min(Mathf.Max(0f, openingSize.x), uMax - uMin);
            float holeV = Mathf.Min(Mathf.Max(0f, openingSize.y), vMax - vMin);

            Vector3 openingMin = Vector3.zero;
            Vector3 openingMax = Vector3.zero;
            if (axis == 0) {
                // If face is a wall (and not a ceiling / floor), align opening to be as low as possible.
                openingMin[u] = uMin;
                openingMin[v] = UnityEngine.Random.value * (vMax - vMin - holeV) + vMin;
            } else if (axis == 2) {
                // If face is a wall (and not a ceiling / floor), align opening to be as low as possible.
                openingMin[u] = UnityEngine.Random.value * (uMax - uMin - holeU) + uMin;
                openingMin[v] = vMin;
            } else {
                openingMin[u] = UnityEngine.Random.value * (uMax - uMin - holeU) + uMin;
                openingMin[v] = UnityEngine.Random.value * (vMax - vMin - holeV) + vMin;
            }
            openingMax[u] = openingMin[u] + holeU;
            openingMax[v] = openingMin[v] + holeV;
            
            Rect rect = new Rect(openingMin[u], openingMin[v], holeU, holeV);
            aFace.Covered.Add(rect);
            bFace.Covered.Add(rect);

            edge = new Edge(indexA, indexB, axis, plane, overlapMin, overlapMax, openingMin, openingMax);
            aFace.Edges.Add(edge);
            bFace.Edges.Add(edge);
            return true;
        }

        return false;
    }

    // Checks if face is adjacent to outside / central room. Generates opening with certain probability.
    private void GenerateBorderOpening(Face face) {
        if (face.Edges.Count == 0 && UnityEngine.Random.value < probCenterOpening) {
            GetFaceAxes(face.Axis, out int u, out int v);
            Region region = leafRegions[face.Region];
            
            Vector3 openingMin = region.Center;
            Vector3 openingMax = region.Center;
            openingMin[u] -= openingSize[0] * 0.5f;
            openingMin[v] -= openingSize[1] * 0.5f;
            openingMax[u] = openingMin[u] + openingSize[0];
            openingMax[v] = openingMin[v] + openingSize[1];

            Edge edge = new Edge(face.Region, face.Region, face.Axis, face.PlaneCoordinate, region.MinInt, region.MaxInt, openingMin, openingMax); 
            roomAdjacency[face.Region].Add((face.Region, edges.Count));  
            edges.Add(edge);
            face.Edges.Add(edge);
            face.Covered.Add(new Rect(openingMin[u], openingMin[v], openingMax[u] - openingMin[u], openingMax[v] - openingMin[v]));
        }
    }

    // Generate labryinth rooms
    private void GenerateRooms() {
        GameObject root = new GameObject("Generated Labryinth");
        generatedRoot = root.transform;
        generatedRoot.SetParent(transform, false);

        for (int i = 0; i < leafRegions.Count; i++) {
            Region region = leafRegions[i];
            for (int axis = 0; axis < 3; axis++) {
                // Potentially generate opening to outside / central room for each face
                GenerateBorderOpening(region.MinFaces[axis]);
                GenerateBorderOpening(region.MaxFaces[axis]);

                // Generate room faces
                GenerateRoomFace(region.MinFaces[axis]);
                GenerateRoomFace(region.MaxFaces[axis]);
            }
            GenerateRoomObstacles(region);
        }
    }

    private void GetFaceInterior(Face face, out float uMin, out float uMax, out float vMin, out float vMax) {
        Region region = leafRegions[face.Region];
        GetFaceAxes(face.Axis, out int u, out int v);
        uMin = region.MinInt[u];
        uMax = region.MaxInt[u];
        vMin = region.MinInt[v];
        vMax = region.MaxInt[v];
    }

    // Finds a place to place an object with dims uLen x vLen on face
    private Vector2 PlaceObjOnFace(Face face, float uLen, float vLen, out bool success) {
        List<(float, float)> locs = new List<(float, float)>();
        GetFaceInterior(face, out float uMin, out float uMax, out float vMin, out float vMax);
        GenPlacementLocs(uMin, uMax, vMin, vMax, locs);
        ShuffleLocs(locs);
        foreach ((float uPlace, float vPlace) in locs) {
            Rect rect = new Rect(uPlace - uLen * 0.5f, vPlace - vLen * 0.5f, uLen, vLen);
            if (CheckAddPlacement(face, rect)) {
                success = true;
                return new Vector2(uPlace, vPlace);
            }
        }
        success = false;
        return new Vector2(0f, 0f);
    }

    // Checks if placement doesn't overlap with existing objects on face
    private bool CheckAddPlacement(Face face, Rect add) {
        foreach (Rect rect in face.Covered) {
            if (rect.Overlaps(add)) {
                return false;
            }
        }
        face.Covered.Add(add);
        return true;
    }


    private void GenerateRoomFace(Face face) {
        int axis = face.Axis;
        float plane = face.PlaneCoordinate - face.Dir * (shrinkageBorder + wallThickness * 0.5f);
        Region region = leafRegions[face.Region];

        GetFaceAxes(axis, out int u, out int v);

        float uMin = region.MinExt[u], uMax = region.MaxExt[u];
        float vMin = region.MinExt[v], vMax = region.MaxExt[v];
        Material mat = (axis == 1 ? region.FloorMat : region.WallMat);

        // Partition the face at every opening's U boundaries.
        List<float> uCuts = new List<float> { uMin, uMax };
        foreach (Edge edge in face.Edges) {
            uCuts.Add(edge.OpeningMin[u]);
            uCuts.Add(edge.OpeningMax[u]);
        }
        uCuts.Sort();

        for (int i = 0; i < uCuts.Count - 1; i++) {
            float left = uCuts[i];
            float right = uCuts[i + 1];
            if (right - left <= adjacencyEpsilon) continue;

            float midU = (left + right) * 0.5f;

            // Find every opening crossing this strip.
            List<(float min, float max)> intervals = new List<(float, float)>();
            foreach (Edge edge in face.Edges) {
                if (midU > edge.OpeningMin[u] && midU < edge.OpeningMax[u]) {
                    intervals.Add((edge.OpeningMin[v], edge.OpeningMax[v]));
                }
            }
            intervals.Sort((a, b) => a.min.CompareTo(b.min));

            // Merge overlapping openings and draw the solid gaps.
            float cursor = vMin;

            foreach (var interval in intervals) {
                float holeStart = Mathf.Clamp(interval.min, vMin, vMax);
                float holeEnd = Mathf.Clamp(interval.max, vMin, vMax);

                if (holeStart > cursor) {
                    CreateWallPanel(region, axis, plane, left, right, cursor, holeStart, uMin, vMin, mat);
                }
                cursor = Mathf.Max(cursor, holeEnd);
            }

            if (cursor < vMax) {
                CreateWallPanel(region, axis, plane, left, right, cursor, vMax, uMin, vMin, mat);
            }
        }

        foreach (Edge edge in face.Edges) {
            float holeUMin = edge.OpeningMin[u]; float holeUMax = edge.OpeningMax[u];
            float holeVMin = edge.OpeningMin[v]; float holeVMax = edge.OpeningMax[v];
            if (axis == 1) {
                // Generate ladder to ceiling opening
                if (face.Dir > 0) {
                    GameObject ladderObj = new GameObject("Ladder");
                    Ladder ladder = ladderObj.AddComponent<Ladder>();
                    ladder.transform.SetParent(generatedRoot, false);
                    ladder.transform.localPosition = new Vector3((holeUMin + holeUMax) * 0.5f, region.MinExt[1], (holeVMin + holeVMax) * 0.5f);
                    ladder.height = region.MaxExt[1] - region.MinExt[1] + 2f;
                    ladder.GenerateLadder();
                    
                    // Add opening as a covered location on floor, so other obstacles can't be generated into the ladder
                    Face floor = region.MinFaces[1];
                    floor.Covered.Add(new Rect(holeUMin, holeVMin, holeUMax - holeUMin, holeVMax - holeVMin));
                
                    region.Objs.Add(ladderObj);
                }
            } else {
                // Generate ramps to elevated openings.

                // Determine the horizontal width and bottom of the opening.
                float rampWidth;
                float openingBottom;
                if (axis == 0) {
                    // X-normal wall: horizontal direction is Z, vertical is Y.
                    rampWidth = holeVMax - holeVMin;
                    openingBottom = holeUMin;
                } else {
                    // Z-normal wall: horizontal direction is X, vertical is Y.
                    rampWidth = holeUMax - holeUMin;
                    openingBottom = holeVMin;
                }

                float floorY = region.MinInt.y;
                float rampHeight = openingBottom - floorY;

                // No ramp needed if the opening low enough.
                if (rampHeight <= minRampHeight) {
                    continue;
                }

                // Position the ramp so its high end meets the wall.
                Vector3 position = new Vector3(0, floorY, 0);
                Rect baseRect;
                if (axis == 0) {
                    position.z = (holeVMin + holeVMax) * 0.5f;
                    position.x = plane - face.Dir * (rampLength * 0.5f + wallThickness * 0.5f);
                    baseRect = new Rect(position.x - rampLength / 2, position.z - rampWidth / 2, rampLength, rampWidth);
                } else {
                    position.x = (holeUMin + holeUMax) * 0.5f;
                    position.z = plane - face.Dir * (rampLength * 0.5f + wallThickness * 0.5f);
                    baseRect = new Rect(position.x - rampWidth / 2, position.z - rampLength / 2, rampWidth, rampLength);
                }

                // Need to rotate ramp (local +Z is high end) to match opening
                float rotationY = (axis == 0 ? (face.Dir > 0 ? 90f : 270f) : (face.Dir > 0 ? 0f : 180f));

                GameObject ramp = new GameObject("Ramp");
                ramp.transform.SetParent(generatedRoot, false);
                ramp.transform.localPosition = position;

                RampMesh rampMesh = ramp.AddComponent<RampMesh>();
                rampMesh.Init(rampWidth, rampLength, rampHeight, rotationY, rampMaterial, textureScale);
                rampMesh.Generate();

                MeshCollider meshCollider = ramp.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = rampMesh.GetComponent<MeshFilter>().sharedMesh;
                meshCollider.material = rampPhysicMaterial;

                // Add ramp base as covered region on floor, to prevent other obstacles from generating there
                Face floor = region.MinFaces[1];
                floor.Covered.Add(baseRect);

                region.Objs.Add(ramp);
            }

            // Draw doors for each opening
            if (edge.Door == null) {
                GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
                door.name = "Door";
                door.transform.SetParent(generatedRoot, false);

                Vector3 center = Vector3.zero;
                center[u] = (holeUMin + holeUMax) * 0.5f;
                center[v] = (holeVMin + holeVMax) * 0.5f;
                center[axis] = edge.PlaneCoordinate;

                Vector3 size = Vector3.zero;
                size[u] = (holeUMax - holeUMin);
                size[v] = (holeVMax - holeVMin); 

                // If door is facing outside / inside, thickness is half
                bool borderDoor = (edge.RegionA == edge.RegionB);
                if (borderDoor) {
                    center[axis] -= face.Dir * wallThickness * 0.5f;
                }
                size[axis] = (wallThickness + shrinkageBorder) * (borderDoor ? 1f : 2f);

                door.transform.localPosition = center;
                door.transform.localRotation = Quaternion.identity;
                door.transform.localScale = size;
                door.GetComponent<Renderer>().sharedMaterial = doorMaterial;

                edge.Door = door;
            }
        }
    }

    private void GenerateRoomObstacles(Region region) {
        Face face = region.MinFaces[1];
        // Find placement for puzzle stand
        Vector2 placement = PlaceObjOnFace(face, 0.5f, 0.5f, out bool success);
        if (!success) {
            Debug.Log("Generation problem, no space for puzzle stand");
        }
        float floorY = region.MinExt[1] + wallThickness;
        Vector3 center = new Vector3(placement.x, floorY, placement.y);
        GameObject puzzleStand = Instantiate(puzzlePrefab);
        puzzleStand.transform.SetParent(generatedRoot, false);
        puzzleStand.transform.localPosition = center;
        PuzzleActivator activator = puzzleStand.GetComponentInChildren<PuzzleActivator>();
        activator.InitBSP(this, region.Ind);
        region.Puzzle = activator;

        // Generate turrets
        for (int i = 0; i < 3; i++) {
            placement = PlaceObjOnFace(face, 1f, 1f, out success);
            center = new Vector3(placement.x, floorY, placement.y);
            GameObject turret = Instantiate(turretPrefab);
            turret.transform.SetParent(generatedRoot, false);
            turret.transform.localPosition = center;
            EnemyFSM fsm = turret.GetComponentInChildren<EnemyFSM>();
            region.Turrets.Add(fsm);
        }

        // Room light for ceiling
        GameObject roomLight = Instantiate(roomLightPrefab);
        roomLight.transform.SetParent(generatedRoot, false);

        Vector3 lightPos = region.Center;
        lightPos.y = region.Max.y - shrinkageBorder - wallThickness - 0.5f;
        roomLight.transform.localPosition = lightPos;
    }

    // Called by puzzle activator on success. Opens doors and deactivates turrets.
    public void ClearRoom(int regionIndex) {
        Region region = leafRegions[regionIndex];
        // Remove doors
        for (int i = 0; i < roomAdjacency[regionIndex].Count; i++) {
            int edgeInd = roomAdjacency[regionIndex][i].Item2;
            Edge edge = edges[edgeInd];
            if (edge.Door != null) {
                Destroy(edge.Door);
                edge.Door = null;
                edges[edgeInd] = edge;
            }
        }
        // Deactivate all turrets in room
        foreach (EnemyFSM turret in region.Turrets) {
            turret.Deactivate();
        }
    }

    // Create a wall panel (3D cube primitive in Unity) that is normal to axis, with the other two dimensions
    // specified by [uMin, uMax] and [vMin, vMax]
    private void CreateWallPanel(Region region, int axis, float plane, float uMin, float uMax, float vMin, float vMax, float faceUMin, float faceVMin, Material mat) {
        if (uMax <= uMin || vMax <= vMin) return;

        GetFaceAxes(axis, out int u, out int v);

        Vector3 center = Vector3.zero;
        Vector3 size = Vector3.zero;

        center[axis] = plane;
        center[u] = (uMin + uMax) * 0.5f;
        center[v] = (vMin + vMax) * 0.5f;

        size[axis] = wallThickness;
        size[u] = uMax - uMin;
        size[v] = vMax - vMin;

        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.transform.SetParent(generatedRoot, false);
        wall.transform.localPosition = center;
        wall.transform.localRotation = Quaternion.identity;
        wall.transform.localScale = size;

        // Modify the cube's UV coordinates, so textures map across entire wall face (rather than per wall piece)
        MeshFilter filter = wall.GetComponent<MeshFilter>();
        Mesh mesh = Instantiate(filter.sharedMesh);

        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;
        Vector2[] uvs = new Vector2[vertices.Length];
        for (int i = 0; i < vertices.Length; i++) {
            int normalAxis = Mathf.Abs(normals[i].x) > 0.5f ? 0 : (Mathf.Abs(normals[i].y) > 0.5f ? 1 : 2);

            // Convert the cube-local vertex into room-local coordinates.
            Vector3 position = Vector3.Scale(vertices[i], size) + center;
            if (normalAxis == axis) {
                // These are the two wall sides, UV coordinates should be relative to entire wall face
                uvs[i] = new Vector2(position[u] - faceUMin, position[v] - faceVMin);
            } else {
                // These are thin sides of the wall
                GetFaceAxes(axis, out int curU, out int curV);
                uvs[i] = new Vector2(position[curU], position[curV]);
            }
            if (axis == 0) {
                // Swap UV coordinates here to make texturing consistent on vertical walls
                (uvs[i][0], uvs[i][1]) = (uvs[i][1], uvs[i][0]);
            }
            uvs[i] = uvs[i] / textureScale;
        }

        mesh.uv = uvs;
        filter.sharedMesh = mesh;

        wall.GetComponent<Collider>().material = wallPhysicMaterial;
        wall.GetComponent<Renderer>().sharedMaterial = mat;

        // Track wall piece in region class
        region.Objs.Add(wall);
    }

    public void SetGameplayActive(Region region, bool active) {
        if (region.Active == active) {
            return;
        }
        foreach (GameObject obj in region.Objs) {
            /*Collider[] colliders = obj.GetComponentsInChildren<Collider>();
            foreach (Collider collider in colliders) {
                collider.enabled = active;
            }

            MonoBehaviour[] scripts = obj.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts) {
                script.enabled = active;
            }*/
            obj.SetActive(active);
        }

        foreach (EnemyFSM turret in region.Turrets) {
            turret.gameObject.SetActive(active);
        }
        region.Puzzle.gameObject.SetActive(active);
        region.Active = active;
    }

    public float DistanceToRegion(Region region, Vector3 pos) {
        Vector3 regMin = generatedRoot.TransformPoint(region.Min);
        Vector3 regMax = generatedRoot.TransformPoint(region.Max);
        Vector3 closest = new Vector3(
            Mathf.Clamp(pos.x, regMin.x, regMax.x),
            Mathf.Clamp(pos.y, regMin.y, regMax.y),
            Mathf.Clamp(pos.z, regMin.z, regMax.z)
        );
        return (pos - closest).sqrMagnitude;
    }

    public bool InRegion(Region region, Vector3 pos) {
        Vector3 regMin = generatedRoot.TransformPoint(region.Min);
        Vector3 regMax = generatedRoot.TransformPoint(region.Max);
        return IsInsideBounds(pos, regMin, regMax);
    }

    private void SetCurRegionActive() {
        if (curRegion != null) {
            // Activate all neighboring rooms
            SetGameplayActive(curRegion, true);
            foreach ((int to, int e) in roomAdjacency[curRegion.Ind]) {
                Region nei = leafRegions[to];
                SetGameplayActive(nei, true);
            }
        }
    }

    private void Update() {
        // If no longer in current room, update current room and load in adjacent rooms
        if (curRegion != null && !InRegion(curRegion, player.position)) {
            SetGameplayActive(curRegion, false);
            Region nxtRegion = null;
            foreach ((int to, int e) in roomAdjacency[curRegion.Ind]) {
                Region nei = leafRegions[to];
                SetGameplayActive(nei, false);
                if (InRegion(nei, player.position)) {
                    nxtRegion = nei;
                }
            }
            curRegion = nxtRegion;
            SetCurRegionActive();
        }

        // The below check is expensive (iterates all rooms), so only perform on fixed timer interval
        timer += Time.deltaTime;
        if (timer < updateInterval) return;
        timer = 0f;
        if (curRegion == null) {
            foreach (Region region in leafRegions) {
                if (InRegion(region, player.position)) {
                    curRegion = region;
                    break;
                }
            }
            SetCurRegionActive();
        }
    }
}
