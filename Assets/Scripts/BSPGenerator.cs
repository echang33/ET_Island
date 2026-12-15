/*
 * BSPGenerator.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Builds the procedural labyrinth using binary space partitioning, connected room openings, ramps, and lights.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BSPGenerator : MonoBehaviour {
    public Transform player;

    [Header("Game Manager")]
    public GameManager gameManager;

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
    public float updateInterval = 0.5f;
    private float timer;
    private Region curRegion;

    [Header("Adjacency")]
    [Min(0f)] public float minFaceOverlap = 3f;

    [Header("Walls and Openings")]
    [Min(0.01f)] public float wallThickness = 0.2f;
    public Vector2 openingSize = new Vector2(2f, 2f);
    public int placeGranularity = 10;

    public float probCenterOpening = 0.5f;
    public float maxYOffsetCentralOpening = 500f;

    [Header("Ramps / Ladders")]
    public float rampLength = 2f;
    public float minRampHeight = 0.5f;
    public float ladderExtraHeight = 1f;
    public float minLadderHeight = 3f;

    [Header("Lasers")]
    public float laserRadius = 0.1f;
    public float oscillateLen = 6f; // Oscillating length of laser (off-center) 
    public float laserHeight = 1f; // Height of oscilatting laser off ground
    public float maxLaserHeight = 4f;
    public int stillLasersPerAxis = 2;
    public int movingLasersPerAxis = 1;

    public int centralLasers = 50;
    public float centralLaserRadius = 0.5f;

    [Header("Platforms")]
    public Vector3 platformSize = new Vector3(15f, 0.5f, 15f);
    public float platformHeightDifference = 3f;
    public float platformGap = 1f;
    public float killswitchYOffset = 10f; // Y offset from center of labryinth where killswitch is generated
    public int turnIncrease = 3; // Determines wideness of spiral staircase
    
    [Header("Obstacles")]
    public float turretLen = 2f;
    public float standLen = 2f;
    public int numTurrets = 3;

    [Header("Randomness")]
    [Tooltip("Seeds both random generators so the same settings reproduce the room layout.")]
    public int seed = 42;
    public bool fixedSeed = false;

    [Header("Background Loading")]
    [Tooltip("Approximate milliseconds of generation work per frame during the opening.")]
    [Min(1f)] public float generationFrameBudgetMs = 4f;
    public bool IsGenerated { get; private set; }

    [Header("Materials")]
    public Material rampMaterial;
    public Material doorMaterial;
    public List<Material> wallMaterials;
    public List<Material> floorMaterials;
    public Material cavityWallMaterial;
    public Material platformMaterial;
    public Material finalPlatformMaterial;
    public Material highlightMaterial;

    [Header("Surface Physics")]
    public PhysicMaterial rampPhysicMaterial;
    public PhysicMaterial wallPhysicMaterial;
    
    [Header("Texture Tiling")]
    [Tooltip("World units per texture repeat; must be nonzero.")]
    public float textureScale = 10.0f;

    [Header("Lights")]
    public GameObject roomLightPrefab;
    public GameObject killswitch;

    [Header("Prefabs")]
    public GameObject puzzlePrefab;
    public GameObject turretPrefab;
    public GameObject laserPrefab;
    [Tooltip("Ladder prefab placed below the final central spiral platform.")]
    public GameObject ladderPrefab;

    public class Region {
        public Vector3 Min, Max, MinInt, MaxInt;
        public Material FloorMat;
        public Material WallMat;
        public List<Face> MinFaces, MaxFaces;

        // Neighboring rooms and the edges connecting this room to them.
        public List<Region> Neighbors;
        public List<Edge> Edges;

        // Turrets generated in the room
        public List<EnemyFSM> Turrets;
        // Puzzle activator for this room
        public PuzzleActivator Puzzle;
        // All walls, doors, ramps, ladders in region
        public List<GameObject> Objs;
        // Whether or not scripts / colliders in Region are active (for optimization)
        public bool Active;

        public Region(Vector3 min, Vector3 max, float wallThickness) {
            Min = min;
            Max = max;
            MinInt = Min + wallThickness * Vector3.one;
            MaxInt = Max - wallThickness * Vector3.one;

            // Leaf rooms receive materials from the generator's serialized palettes.
            // Avoid looking up a built-in shader that may be stripped from URP builds.
            MinFaces = new List<Face>();
            MaxFaces = new List<Face>();
            Neighbors = new List<Region>();
            Edges = new List<Edge>();
            Turrets = new List<EnemyFSM>();
            Puzzle = null;
            Objs = new List<GameObject>();
            Active = true;
        }

        public Vector3 Size => Max - Min;
        public Vector3 Center => (Min + Max) * 0.5f;
    }

    public class Face {
        public Region Region;
        public int Axis;
        public int Dir; // Either -1 or +1
        public float PlaneCoordinate;
        public List<Edge> Edges;
        // Rectangle areas that are covered on the face. Tracked to prevent generating overlapping structures
        public List<Rect> Covered;
        // Flag indicating if face is exposed to central room
        public bool Exposed;

        public Face(Region region, int axis, float planeCoordinate, int dir) {
            Region = region;
            Axis = axis;
            PlaneCoordinate = planeCoordinate;
            Dir = dir;
            Edges = new List<Edge>();
            Covered = new List<Rect>();
            Exposed = false;
        }
    }

    public class Edge {
        public Region RegionA;
        public Region RegionB;

        // 0 = X-normal face, 1 = Y-normal face, 2 = Z-normal face.
        public int Axis;
        public float PlaneCoordinate;

        // Only the two coordinates lying in the face are relevant.
        public Vector3 OverlapMin;
        public Vector3 OverlapMax;
        public Vector3 OpeningMin;
        public Vector3 OpeningMax;

        // Reference to door for this edge. Set to null if door is
        // already open (from puzzle being solved).
        public GameObject Door;

        public Edge(Region a, Region b, int axis, float plane, Vector3 overlapMin,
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

    const float epsilon = 0.001f;
    private List<Region> leafRegions = new List<Region>();
    private readonly List<Region> centralRegions = new List<Region>();
    private System.Random layoutRandom;
    private Transform generatedRoot;
    private List<Vector3> centralWallPoints = new List<Vector3>();
    private Region spawnRoom;

    // Inner and outer borders of labryinth
    private Vector3 outerMin, outerMax, innerMin, innerMax;

    private void Awake() {
        SetSettings();

        // Direct Play mode still builds before GameManager.Start reads the spawn.
        // The opening loader instead builds while this scene is inactive.
        if (!GameplayPreloader.IsPreloading(gameObject.scene)) Generate();
    }

    public void SetSettings() {
        // Fixed vs set seed
        if (GameSettings.UseFixedSeed) {
            fixedSeed = true;
            seed = GameSettings.Seed;
        } else {
            fixedSeed = false;
        }

        // Sets different generation parameters based on difficulty settings
        switch (GameSettings.Difficulty) {
            case Difficulty.Easy:
                maxYOffsetCentralOpening = 500f;
                probCenterOpening = 0.5f;
                stillLasersPerAxis = 2;
                movingLasersPerAxis = 1;
                numTurrets = 3;
                break;

            case Difficulty.Normal:
                maxYOffsetCentralOpening = 500f;
                probCenterOpening = 0.25f;
                stillLasersPerAxis = 3;
                movingLasersPerAxis = 2;
                numTurrets = 4;
                break;

            case Difficulty.Hard:
                maxYOffsetCentralOpening = 0f;
                probCenterOpening = 0.25f;
                stillLasersPerAxis = 3;
                movingLasersPerAxis = 2;
                numTurrets = 6;
                break;
            case Difficulty.AI:
                maxYOffsetCentralOpening = 0f;
                probCenterOpening = 0f;
                stillLasersPerAxis = 4;
                movingLasersPerAxis = 3;
                numTurrets = 8;
                break;
        }
    }

    public void Generate() {
        var pending = new Stack<IEnumerator>();
        pending.Push(GenerateOverFrames());
        while (pending.Count > 0) {
            IEnumerator routine = pending.Peek();
            if (!routine.MoveNext()) pending.Pop();
            else if (routine.Current is IEnumerator nested) pending.Push(nested);
        }
    }

    public IEnumerator GenerateOverFrames() {
        if (IsGenerated) yield break;

        if (fixedSeed) {
            UnityEngine.Random.InitState(seed);
            layoutRandom = new System.Random(seed);
        } else {
            layoutRandom = new System.Random();
        }

        // Use BSP to generate irregularly shaped rectangular rooms
        yield return SplitOverFrames(new Region(boundsMin, boundsMax, wallThickness));
        yield return CreateFacesOverFrames();

        // Hollow out center and remove outer ring or regions
        outerMin = boundsMin + (boundsMax - boundsMin) * outerRemoveBorder;
        outerMax = boundsMin + (boundsMax - boundsMin) * (1 - outerRemoveBorder);
        innerMin = boundsMin + (boundsMax - boundsMin) * innerRemoveBorder;
        innerMax = boundsMin + (boundsMax - boundsMin) * (1 - innerRemoveBorder);
        yield return RemoveRegionsRingOverFrames(outerMin, outerMax, innerMin, innerMax);
        if (leafRegions.Count == 0)
            throw new InvalidOperationException("The BSP settings removed every room.");

        // Create graph, where edges connect rooms that share a face
        yield return BuildAdjacencyGraphOverFrames();

        // Find corner room (player spawns there)
        Region corner = leafRegions[0];
        for (int i = 1; i < leafRegions.Count; i++) {
            Region cur = leafRegions[i];
            float curVal = cur.Center[0] + cur.Center[1] + cur.Center[2];
            float prvVal = corner.Center[0] + corner.Center[1] + corner.Center[2];
            if (curVal > prvVal) {
                corner = cur;
            }
        }
        spawnRoom = corner;

        // Generate rooms forming the labryinth
        yield return GenerateRoomsOverFrames();
        yield return GenerateCentralRoomOverFrames();

        // Deactivate all rooms (only load in nearby)
        double batchStart = Time.realtimeSinceStartupAsDouble;
        foreach (Region region in leafRegions) {
            SetGameplayActive(region, false);
            if (ShouldYieldGeneration(batchStart)) {
                yield return null;
                batchStart = Time.realtimeSinceStartupAsDouble;
            }
        }

        // Set player spawn point
        Vector3 spawnPoint = spawnRoom.Center;
        gameManager.spawn.position = generatedRoot.TransformPoint(spawnPoint);
        
        // Set current room as spawn room
        curRegion = spawnRoom;
        SetCurRegionActive();
        IsGenerated = true;
    }

    private bool ShouldYieldGeneration(double batchStart) {
        return Time.realtimeSinceStartupAsDouble - batchStart
            >= Mathf.Max(1f, generationFrameBudgetMs) / 1000f;
    }

    private bool IsInsideBounds(Vector3 p, Vector3 boxMin, Vector3 boxMax) {
        return (p.x >= boxMin.x && p.y >= boxMin.y && p.z >= boxMin.z) &&
                (p.x <= boxMax.x && p.y <= boxMax.y && p.z <= boxMax.z);
    }

    public bool IsInCentralRoom(Vector3 worldPosition) {
        if (!IsGenerated || generatedRoot == null) return false;
        Vector3 localPosition = generatedRoot.InverseTransformPoint(worldPosition);
        foreach (Region region in centralRegions) {
            if (IsInsideBounds(localPosition, region.Min, region.Max)) return true;
        }
        return false;
    }

    private bool BoxesOverlap(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB) {
        return minA.x <= maxB.x && maxA.x >= minB.x &&
            minA.y <= maxB.y && maxA.y >= minB.y &&
            minA.z <= maxB.z && maxA.z >= minB.z;
    }

    // Returns if A is contained in B
    private bool BoxContained(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB) {
        return minA.x >= minB.x && maxA.x <= maxB.x && 
            minA.y >= minB.y && maxA.y <= maxB.y && 
            minA.z >= minB.z && maxA.z <= maxB.z;
    }

    // Leaves a rectangular "ring" of regions, hollowing out the center and border
    private IEnumerator RemoveRegionsRingOverFrames(Vector3 outerMin, Vector3 outerMax, Vector3 innerMin, Vector3 innerMax) {
        double batchStart = Time.realtimeSinceStartupAsDouble;
        centralRegions.Clear();
        HashSet<Region> toRemove = new HashSet<Region>();
        foreach (Region region in leafRegions) {
            if (ShouldYieldGeneration(batchStart)) {
                yield return null;
                batchStart = Time.realtimeSinceStartupAsDouble;
            }
            bool inside = BoxesOverlap(region.Min, region.Max, innerMin, innerMax) || BoxContained(region.Min, region.Max, innerMin, innerMax);
            bool outside = outerRemoveBorder > epsilon && !BoxContained(region.Min, region.Max, outerMin, outerMax);

            if (inside || outside) {
                toRemove.Add(region);

                if (inside) {
                    centralRegions.Add(region);
                    // Mark all faces adjacent to removed room as being exposed to central room
                    foreach (Region other in leafRegions) {
                        if (region != other && GetFaceOverlap(region, other, out Face face)) {
                            face.Exposed = true;
                        }
                    }
                }
            }
        }
        leafRegions.RemoveAll(region => toRemove.Contains(region));
    }

    // BSP generation
    private IEnumerator SplitOverFrames(Region initialRegion) {
        var pending = new Stack<Region>();
        pending.Push(initialRegion);
        double batchStart = Time.realtimeSinceStartupAsDouble;
        while (pending.Count > 0) {
            if (ShouldYieldGeneration(batchStart)) {
                yield return null;
                batchStart = Time.realtimeSinceStartupAsDouble;
            }
            Region region = pending.Pop();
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
                leafRegions.Add(region);
                continue;
            }

            Split(region, available[layoutRandom.Next(available.Count)], out Region first, out Region second);

            // Preserve the original depth-first traversal and seeded layout.
            pending.Push(second);
            pending.Push(first);
        }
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
        float splitPosition = splitMin + (float)layoutRandom.NextDouble() * (splitMax - splitMin);

        Vector3 firstMax = max;
        Vector3 secondMin = min;
        firstMax[i] = splitPosition;
        secondMin[i] = splitPosition;

        first = new Region(min, firstMax, wallThickness);
        second = new Region(secondMin, max, wallThickness);
    }

    // Returns the two axes lying in a face, in ascending order.
    private static void GetFaceAxes(int axis, out int u, out int v) {
        u = axis == 0 ? 1 : 0;
        v = axis == 2 ? 1 : 2;
    }

    private static Vector3 FaceCoordsTo3D(int axis, int u, int v, float axisCoord, float uCoord, float vCoord) {
        Vector3 ret = Vector3.zero;
        ret[axis] = axisCoord;
        ret[u] = uCoord;
        ret[v] = vCoord;
        return ret;
    } 

    private static bool ApproximatelyEqual(float a, float b, float epsilon) {
        return Mathf.Abs(a - b) <= epsilon;
    }

    // Create graph where each region is a node, and edges connect regions that touch on a face
    private IEnumerator BuildAdjacencyGraphOverFrames() {
        double batchStart = Time.realtimeSinceStartupAsDouble;
        for (int i = 0; i < leafRegions.Count; i++) {
            if (ShouldYieldGeneration(batchStart)) {
                yield return null;
                batchStart = Time.realtimeSinceStartupAsDouble;
            }
            for (int j = i + 1; j < leafRegions.Count; j++) {
                Region a = leafRegions[i];
                Region b = leafRegions[j];

                if (TryCreateEdge(a, b, out Edge edge)) {
                    a.Neighbors.Add(b);
                    b.Neighbors.Add(a);
                    a.Edges.Add(edge);
                    b.Edges.Add(edge);
                }
            }
        }
    }

    private void GenPlacementLocs(float uMin, float uMax, float vMin, float vMax, List<(float, float)> locs) {
        // Generate positions spaced out by placeCellSize
        float uSize = (uMax - uMin) / placeGranularity;
        float vSize = (vMax - vMin) / placeGranularity;
        for (int i = 1; i < placeGranularity; i++) {
            float iLoc = i * uSize + uMin;
            for (int j = 0; j < placeGranularity; j++) {
                float jLoc = j * vSize + vMin;
                locs.Add((iLoc, jLoc));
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
    private IEnumerator CreateFacesOverFrames() {
        double batchStart = Time.realtimeSinceStartupAsDouble;
        for (int i = 0; i < leafRegions.Count; i++) {
            if (ShouldYieldGeneration(batchStart)) {
                yield return null;
                batchStart = Time.realtimeSinceStartupAsDouble;
            }
            Region region = leafRegions[i];
            for (int axis = 0; axis < 3; axis++) {
                // Create Face objects for each region
                Face minFace = new Face(region, axis, region.Min[axis], -1);
                Face maxFace = new Face(region, axis, region.Max[axis], 1);
                region.MinFaces.Add(minFace);
                region.MaxFaces.Add(maxFace);
            }
        }
    }

    // Returns true if regionA and regionB overlap on a face. Return the overlapping face on regionB.
    private bool GetFaceOverlap(Region a, Region b, out Face face) {
        face = null;

        for (int axis = 0; axis < 3; axis++) {
            // To share a face, the max of one region must match with the min of the other region
            // on some axis.
            bool aBeforeB = ApproximatelyEqual(a.Max[axis], b.Min[axis], epsilon);
            bool bBeforeA = ApproximatelyEqual(b.Max[axis], a.Min[axis], epsilon);

            if (!aBeforeB && !bBeforeA) continue;

            Face bFace = aBeforeB ? b.MinFaces[axis] : b.MaxFaces[axis];

            GetFaceAxes(axis, out int u, out int v);

            // Need to account for wall thickness by using interior face regions.
            float uMin = Mathf.Max(a.MinInt[u], b.MinInt[u]);
            float uMax = Mathf.Min(a.MaxInt[u], b.MaxInt[u]);
            float vMin = Mathf.Max(a.MinInt[v], b.MinInt[v]);
            float vMax = Mathf.Min(a.MaxInt[v], b.MaxInt[v]);

            if (uMax >= uMin && vMax >= vMin) {
                face = bFace;
                return true;
            }
        }

        return false;
    }

    // Tries to create an edge between regions a and b. An edge can be created if the two regions
    // share a face and the overlapping region on that face is larger than a fixed minimum.
    private bool TryCreateEdge(Region a, Region b, out Edge edge) {
        edge = null;

        for (int axis = 0; axis < 3; axis++) {
            // To share a face, the max of one region must match with the min of the other region
            // on some axis.
            bool aBeforeB = ApproximatelyEqual(a.Max[axis], b.Min[axis], epsilon);
            bool bBeforeA = ApproximatelyEqual(b.Max[axis], a.Min[axis], epsilon);

            if (!aBeforeB && !bBeforeA) continue;

            Face aFace = aBeforeB ? a.MaxFaces[axis] : a.MinFaces[axis];
            Face bFace = aBeforeB ? b.MinFaces[axis] : b.MaxFaces[axis];

            float plane = aBeforeB
                ? (a.Max[axis] + b.Min[axis]) * 0.5f
                : (b.Max[axis] + a.Min[axis]) * 0.5f;
            GetFaceAxes(axis, out int u, out int v);

            // Need to account for wall thickness by using interior face regions.
            float uMin = Mathf.Max(a.MinInt[u], b.MinInt[u]);
            float uMax = Mathf.Min(a.MaxInt[u], b.MaxInt[u]);
            float vMin = Mathf.Max(a.MinInt[v], b.MinInt[v]);
            float vMax = Mathf.Min(a.MaxInt[v], b.MaxInt[v]);

            if (uMax - uMin < minFaceOverlap || vMax - vMin < minFaceOverlap) {
                continue;
            }

            Vector3 overlapMin = FaceCoordsTo3D(axis, u, v, 0f, uMin, vMin);
            Vector3 overlapMax = FaceCoordsTo3D(axis, u, v, 0f, uMax, vMax);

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

            edge = new Edge(a, b, axis, plane, overlapMin, overlapMax, openingMin, openingMax);
            aFace.Edges.Add(edge);
            bFace.Edges.Add(edge);
            return true;
        }

        return false;
    }

    // Checks if face is exposed to the central cavity, and if yes, generates an opening with a certain probability
    private void GenerateBorderOpening(Face face) {
        if (face.Edges.Count == 0 && face.Exposed) {
            // Don't generate openings on ceiling of central cavity
            if (face.Axis == 1 && face.PlaneCoordinate < face.Region.Center[1]) {
                return;
            }

            // Exposed faces have a chance of generating a door to central room.
            // The central door on the bottom face is an exception and always has a door.
            Vector3 centerDown = (boundsMin + boundsMax) / 2;
            centerDown[1] = face.Region.Center[1];
            bool bottomCenter = (face.Axis == 1 && face.PlaneCoordinate > face.Region.Center[1] && InRegion(face.Region, centerDown));
            if (UnityEngine.Random.value < probCenterOpening || bottomCenter) {
                GetFaceAxes(face.Axis, out int u, out int v);
                Region region = face.Region;

                Vector3 openingMin = region.Center;
                Vector3 openingMax = region.Center;
                openingMin[u] -= openingSize[0] * 0.5f;
                openingMin[v] -= openingSize[1] * 0.5f;
                openingMax[u] = openingMin[u] + openingSize[0];
                openingMax[v] = openingMin[v] + openingSize[1];

                // Don't generate openings too high in labryinth (forces player to walk more)
                if (openingMax[1] > (boundsMin[1] + boundsMax[1]) * 0.5f + maxYOffsetCentralOpening) {
                    return;
                }

                // Add an edge to null for openings to central cavity
                Edge edge = new Edge(region, null, face.Axis, face.PlaneCoordinate, region.MinInt, region.MaxInt, openingMin, openingMax);
                region.Neighbors.Add(region);
                region.Edges.Add(edge);
                face.Edges.Add(edge);
                face.Covered.Add(new Rect(openingMin[u], openingMin[v], openingMax[u] - openingMin[u], openingMax[v] - openingMin[v]));
            } else {
                // Otherwise, add point to list (these are candidate points to generate lasers on)
                Vector3 pt = face.Region.Center;
                pt[face.Axis] = face.PlaneCoordinate;
                centralWallPoints.Add(pt);
            }
        }
    }

    // Generate labryinth rooms
    private IEnumerator GenerateRoomsOverFrames() {
        double batchStart = Time.realtimeSinceStartupAsDouble;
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
                if (ShouldYieldGeneration(batchStart)) {
                    yield return null;
                    batchStart = Time.realtimeSinceStartupAsDouble;
                }
            }
            GenerateRoomObstacles(region);
            if (ShouldYieldGeneration(batchStart)) {
                yield return null;
                batchStart = Time.realtimeSinceStartupAsDouble;
            }
        }
        Physics.SyncTransforms();
    }

    private void GetFaceInterior(Face face, out float uMin, out float uMax, out float vMin, out float vMax) {
        Region region = face.Region;
        GetFaceAxes(face.Axis, out int u, out int v);
        uMin = region.MinInt[u];
        uMax = region.MaxInt[u];
        vMin = region.MinInt[v];
        vMax = region.MaxInt[v];
    }

    // Finds a location to place an object with dims uLen x vLen on face. Optionally checks opposite face too 
    // (for lasers spanning opposite faces)
    private bool PlaceObjOnFace(Face face, float uLen, float vLen, out Vector2 loc, Face face2 = null) {
        List<(float, float)> locs = new List<(float, float)>();
        GetFaceInterior(face, out float uMin, out float uMax, out float vMin, out float vMax);
        GenPlacementLocs(uMin, uMax, vMin, vMax, locs);
        ShuffleLocs(locs);
        return PlaceObjGivenLocs(locs, face, uLen, vLen, out loc, face2);
    }

    private bool PlaceObjGivenLocs(List<(float, float)> locs, Face face, float uLen, float vLen, out Vector2 loc, Face face2 = null) {    
        foreach ((float uPlace, float vPlace) in locs) {
            Rect rect = new Rect(uPlace - uLen * 0.5f, vPlace - vLen * 0.5f, uLen, vLen);
            if (CheckPlacement(face, rect)) {
                if (face2 == null || CheckPlacement(face2, rect)) {
                    face.Covered.Add(rect);
                    if (face2 != null) {
                        face2.Covered.Add(rect);
                    }
                    loc = new Vector2(uPlace, vPlace);
                    return true;
                }
            }
        }
        loc = default;
        return false;
    }

    private bool ContainsRect(Rect outer, Rect inner) {
        return outer.xMin <= inner.xMin && outer.yMin <= inner.yMin && outer.xMax >= inner.xMax && outer.yMax >= inner.yMax;
    }

    // Checks if placement doesn't overlap with existing objects on face
    private bool CheckPlacement(Face face, Rect rect) {
        // Check that rectangle fits in face
        GetFaceInterior(face, out float uMin, out float uMax, out float vMin, out float vMax);
        Rect faceRect = new Rect(uMin, vMin, uMax - uMin, vMax - vMin);
        if (!ContainsRect(faceRect, rect)) {
            return false;
        }

        foreach (Rect existing in face.Covered) {
            if (existing.Overlaps(rect)) {
                return false;
            }
        }
        return true;
    }

    private void GenerateRoomFace(Face face) {
        int axis = face.Axis;
        float plane = face.PlaneCoordinate - face.Dir * wallThickness * 0.5f;
        Region region = face.Region;

        GetFaceAxes(axis, out int u, out int v);

        float uMin = region.Min[u], uMax = region.Max[u];
        float vMin = region.Min[v], vMax = region.Max[v];
        Material mat = (axis == 1 ? region.FloorMat : region.WallMat);
        if (face.Exposed && cavityWallMaterial != null) {
            mat = cavityWallMaterial;
        }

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
            if (right - left <= epsilon) continue;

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
                    GameObject wall = CreateWallPanel(axis, plane, left, right, cursor, holeStart, uMin, vMin, mat);
                    if (!face.Exposed) {
                        // Only add non-exposed walls to be tracked by region. This is because tracked walls
                        // are selectively loaded, but exposed wall always need to be visible (from central room).
                        region.Objs.Add(wall);
                    }
                }
                cursor = Mathf.Max(cursor, holeEnd);
            }

            if (cursor < vMax) {
                GameObject wall = CreateWallPanel(axis, plane, left, right, cursor, vMax, uMin, vMin, mat);
                if (!face.Exposed) {
                    // Only add non-exposed walls to be tracked by region. This is because tracked walls
                    // are selectively loaded, but exposed wall always need to be visible (from central room).
                    region.Objs.Add(wall);
                }
            }
        }

        foreach (Edge edge in face.Edges) {
            float holeUMin = edge.OpeningMin[u]; float holeUMax = edge.OpeningMax[u];
            float holeVMin = edge.OpeningMin[v]; float holeVMax = edge.OpeningMax[v];
            
            // Draw doors for each opening
            if (edge.Door == null) {
                GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
                door.name = "Door";
                door.transform.SetParent(generatedRoot, false);

                Vector3 center = FaceCoordsTo3D(axis, u, v, edge.PlaneCoordinate, (holeUMin + holeUMax) * 0.5f, (holeVMin + holeVMax) * 0.5f);
                Vector3 size = FaceCoordsTo3D(axis, u, v, edge.PlaneCoordinate, holeUMax - holeUMin, holeVMax - holeVMin);

                // If door is facing outside / inside, thickness is half
                bool borderDoor = edge.RegionB == null;
                if (borderDoor) {
                    center[axis] -= face.Dir * wallThickness * 0.5f;
                    TargetHighlight highlight = door.AddComponent<TargetHighlight>();
                    highlight.Init(highlightMaterial);
                }
                size[axis] = wallThickness * (borderDoor ? 1f : 2f);

                door.transform.localPosition = center;
                door.transform.localRotation = Quaternion.identity;
                door.transform.localScale = size;
                door.GetComponent<Renderer>().sharedMaterial = doorMaterial;

                edge.Door = door;
            }

            if (axis == 1) {
                // Generate ladder to ceiling opening
                if (face.Dir > 0) {
                    GameObject ladderObj = new GameObject("Ladder");
                    Ladder ladder = ladderObj.AddComponent<Ladder>();
                    ladder.transform.SetParent(generatedRoot, false);
                    ladder.transform.localPosition = new Vector3((holeUMin + holeUMax) * 0.5f, region.Min[1], (holeVMin + holeVMax) * 0.5f);
                    ladder.height = region.Max[1] - region.Min[1] + ladderExtraHeight;
                    ladder.GenerateLadder();

                    // Add opening as a covered location on floor, so other obstacles can't be generated into the ladder
                    Face floor = region.MinFaces[1];
                    floor.Covered.Add(new Rect(holeUMin, holeVMin, holeUMax - holeUMin, holeVMax - holeVMin));

                    if (!region.MaxFaces[1].Exposed) {
                        region.Objs.Add(ladderObj);
                    }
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
        }
    }

    private void GenerateLasers(Region region, bool oscillate) {
        // Generate lasers
        if (oscillate) {
            for (int axis = 0; axis < 3; axis++) {
                GetFaceAxes(axis, out int u, out int v);
                Face minFace = region.MinFaces[axis];
                Face maxFace = region.MaxFaces[axis];

                for (int i = 0; i < movingLasersPerAxis; i++) {
                    List<(float, float)> locs = new List<(float, float)>();
                    GetFaceInterior(minFace, out float uMin, out float uMax, out float vMin, out float vMax);
                    // Place laser so that it can't oscilate out of the room
                    // For non-vertical lasers, generate them close to the floor so they can hit the player
                    if (axis == 0) {
                        GenPlacementLocs(uMin + laserHeight, uMin + laserHeight, vMin + oscillateLen, vMax - oscillateLen, locs);
                    } else if (axis == 1) {
                        GenPlacementLocs(uMin + oscillateLen, uMax - oscillateLen, vMin + oscillateLen, vMax - oscillateLen, locs);
                    } else {
                        GenPlacementLocs(uMin + oscillateLen, uMax - oscillateLen, vMin + laserHeight, vMin + laserHeight, locs);
                    }
                    ShuffleLocs(locs);

                    if (!PlaceObjGivenLocs(locs, minFace, laserRadius, laserRadius, out Vector2 placement, maxFace)) {
                        Debug.Log("No space for laser to generate");
                        continue;
                    }
                    Vector3 center = FaceCoordsTo3D(axis, u, v, region.Center[axis], placement.x, placement.y);
                    Vector3 laserAxis = Vector3.zero;
                    laserAxis[axis] = 1f;

                    Vector3 movementDirection;
                    if (axis == 1) {
                        // Vertical lasers get a randomized direction perpendicular to their axis.
                        movementDirection = Vector3.zero;
                    } else {
                        // Movement direction is parallel to ground, perpendicular to laser
                        movementDirection = Vector3.zero;
                        movementDirection[axis == 0 ? 2 : 0] = 1f;
                    }

                    GameObject laserObj = Instantiate(laserPrefab);
                    laserObj.transform.SetParent(generatedRoot, false);

                    Laser laser = laserObj.GetComponent<Laser>();
                    laser.timeOffset = UnityEngine.Random.Range(0f, laser.cycleDuration);
                    laser.InitializeLocal(center, laserAxis, region.MaxInt[axis] - region.MinInt[axis], movementDirection, oscillateLen, laserRadius);

                    if (axis == 1) {
                        laser.GenRandomDir();
                    }
                    region.Objs.Add(laserObj);
                }
            }
        } else {
            // For stationary lasers, we allow non-axis aligned lasers.
            for (int axis = 0; axis < 3; axis++) {
                GetFaceAxes(axis, out int u, out int v);
                Face minFace = region.MinFaces[axis];
                Face maxFace = region.MaxFaces[axis];

                for (int i = 0; i < stillLasersPerAxis; i++) {
                    List<(float, float)> locs = new List<(float, float)>();
                    GetFaceInterior(minFace, out float uMin, out float uMax, out float vMin, out float vMax);
                    if (axis == 0) {
                        uMax = uMin + maxLaserHeight;
                    } else if (axis == 2) {
                        vMax = vMin + maxLaserHeight;
                    }
                    GenPlacementLocs(uMin, uMax, vMin, vMax, locs);
                    ShuffleLocs(locs);

                    bool foundMin = PlaceObjGivenLocs(locs, minFace, laserRadius, laserRadius, out Vector2 minPlace);
                    ShuffleLocs(locs);
                    bool foundMax = PlaceObjGivenLocs(locs, maxFace, laserRadius, laserRadius, out Vector2 maxPlace);
                    if (!foundMin || !foundMax) {
                        Debug.Log("No space for laser to generate");
                        continue;
                    }

                    Vector3 pointA = FaceCoordsTo3D(
                        axis, u, v,
                        minFace.PlaneCoordinate + wallThickness,
                        minPlace.x, minPlace.y);

                    Vector3 pointB = FaceCoordsTo3D(
                        axis, u, v,
                        maxFace.PlaneCoordinate - wallThickness,
                        maxPlace.x, maxPlace.y);

                    GameObject laserObj = Instantiate(laserPrefab);
                    laserObj.transform.SetParent(generatedRoot, false);

                    Laser laser = laserObj.GetComponent<Laser>();
                    laser.InitializeBetweenLocalEndpoints(pointA, pointB, Vector3.zero, 0f, laserRadius);
                    region.Objs.Add(laserObj);
                }
            }
        }
    }

    private void GenerateRoomObstacles(Region region) {
        Face floor = region.MinFaces[1];
        // Find placement for puzzle stand
        if (!PlaceObjOnFace(floor, standLen, standLen, out Vector2 placement)) {
            Debug.Log("Generation problem, no space for puzzle stand");
        }
        float floorY = region.Min[1] + wallThickness;
        Vector3 center = new Vector3(placement.x, floorY, placement.y);
        GameObject puzzleStand = Instantiate(puzzlePrefab);
        puzzleStand.transform.SetParent(generatedRoot, false);
        puzzleStand.transform.localPosition = center;
        PuzzleActivator activator = puzzleStand.GetComponentInChildren<PuzzleActivator>();
        activator.InitBSP(this, region);
        region.Puzzle = activator;
        region.Objs.Add(puzzleStand);

        // Don't generate obstacles in spawn room to prevent spawn killing
        if (region != spawnRoom) {
            // Generate turrets
            for (int i = 0; i < numTurrets; i++) {
                PlaceObjOnFace(floor, turretLen, turretLen, out placement);
                center = new Vector3(placement.x, floorY, placement.y);
                GameObject turret = Instantiate(turretPrefab);
                turret.transform.SetParent(generatedRoot, false);
                turret.transform.localPosition = center;
                EnemyFSM fsm = turret.GetComponentInChildren<EnemyFSM>();
                region.Turrets.Add(fsm);
                region.Objs.Add(turret);
            }

            // Generate lasers
            bool laserType = (UnityEngine.Random.Range(0, 2) == 1);
            GenerateLasers(region, laserType);
        }

        // Room light for ceiling
        GameObject roomLight = Instantiate(roomLightPrefab);
        roomLight.transform.SetParent(generatedRoot, false);

        Vector3 lightPos = region.Center;
        lightPos.y = region.Max.y - wallThickness - 0.5f;
        roomLight.transform.localPosition = lightPos;
        region.Objs.Add(roomLight);
    }

    // Called by puzzle activator on success. Opens doors and deactivates turrets.
    public void ClearRoom(Region region) {
        // Remove doors
        foreach (Edge edge in region.Edges) {
            if (edge.Door != null) {
                Destroy(edge.Door);
                edge.Door = null;
            }
        }

        // Deactivate all turrets in room
        foreach (EnemyFSM turret in region.Turrets) {
            turret.Deactivate();
        }

    }

    // Create a wall panel (3D cube primitive in Unity) that is normal to axis, with the other two dimensions
    // specified by [uMin, uMax] and [vMin, vMax]
    private GameObject CreateWallPanel(int axis, float plane, float uMin, float uMax, float vMin, float vMax, float faceUMin, float faceVMin, Material mat) {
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
        return wall;
    }

    private IEnumerator GenerateCentralRoomOverFrames() {
        double batchStart = Time.realtimeSinceStartupAsDouble;
        int cnt = 0;
        int it = 0;
        float minLaserLen = 100f;
        // Generate lasers spanning across central room
        while (it < 10000 && cnt < centralLasers) {
            int ind1 = UnityEngine.Random.Range(0, centralWallPoints.Count);
            int ind2 = UnityEngine.Random.Range(0, centralWallPoints.Count);
            Vector3 pointA = centralWallPoints[ind1];
            Vector3 pointB = centralWallPoints[ind2];
            Vector3 diff = pointB - pointA;
            if (Mathf.Abs(diff[0]) > minLaserLen && Mathf.Abs(diff[1]) > minLaserLen && Mathf.Abs(diff[2]) > minLaserLen) {
                GameObject laserObj = Instantiate(laserPrefab);
                laserObj.transform.SetParent(generatedRoot, false);

                Laser laser = laserObj.GetComponent<Laser>();
                laser.InitializeBetweenLocalEndpoints(pointA, pointB, Vector3.zero, 0f, centralLaserRadius);
                cnt++;
            }
            it++;
            if (ShouldYieldGeneration(batchStart)) {
                yield return null;
                batchStart = Time.realtimeSinceStartupAsDouble;
            }
        }

        // Move killswitch to the center of the data center
        Vector3 center = (boundsMin + boundsMax) * 0.5f;
        center[1] += killswitchYOffset;
        killswitch.transform.SetParent(generatedRoot, false);
        killswitch.transform.localPosition = center;

        center[1] -= 5f;
        GenerateCentralPlatforms(center, platformHeightDifference, platformSize, platformGap, platformMaterial);

        // Generate ladders between exposed ceilings of adjacent rooms
        for (int i = 0; i < leafRegions.Count; i++) {
            Region reg1 = leafRegions[i];
            if (ShouldYieldGeneration(batchStart)) {
                yield return null;
                batchStart = Time.realtimeSinceStartupAsDouble;
            }
            if (reg1.MaxFaces[1].Exposed) {
                for (int j = i + 1; j < leafRegions.Count; j++) {
                    Region reg2 = leafRegions[j];
                    if (reg2.MaxFaces[1].Exposed) {
                        GenerateHeightDifferenceLadder(reg1, reg2);
                    }
                }
            }
        }
    }

    // Region a and b are assumed to both be regions with their ceiling face exposed to the central cavity.
    // Generates a ladder on the ceiling of the lower region to the taller region.
    private bool GenerateHeightDifferenceLadder(Region a, Region b, float wallOffset = 0.5f) {
        int axis = -1;
        float plane = 0f;

        // Find a shared X- or Z-normal face.
        if (Mathf.Abs(a.Max.x - b.Min.x) <= epsilon || Mathf.Abs(b.Max.x - a.Min.x) <= epsilon) {
            axis = 0;
            plane = Mathf.Abs(a.Max.x - b.Min.x) <= epsilon ? a.Max.x : b.Max.x;
        } else if (Mathf.Abs(a.Max.z - b.Min.z) <= epsilon || Mathf.Abs(b.Max.z - a.Min.z) <= epsilon) {
            axis = 2;
            plane = Mathf.Abs(a.Max.z - b.Min.z) <= epsilon ? a.Max.z : b.Max.z;
        } else {
            return false;
        }

        Region lower = a.Max.y <= b.Max.y ? a : b;
        Region upper = lower == a ? b : a;
        float heightDifference = upper.Max.y - lower.Max.y;
        if (heightDifference < minLadderHeight || heightDifference > 100f) {
            return false;
        }

        // Find the horizontal overlap along the shared face.
        int horizontalAxis = axis == 0 ? 2 : 0;
        float overlapMin = Mathf.Max(lower.MinInt[horizontalAxis], upper.MinInt[horizontalAxis]);
        float overlapMax = Mathf.Min(lower.MaxInt[horizontalAxis], upper.MaxInt[horizontalAxis]);
        if (overlapMax <= overlapMin) {
            return false;
        }

        float horizontalPosition = (overlapMin + overlapMax) * 0.5f;
        Vector3 position = Vector3.zero;
        position[horizontalAxis] = horizontalPosition;
        position.y = lower.Max.y;

        // Offset the ladder from the shared wall into the lower room.
        if (axis == 0) {
            position.x = Mathf.Abs(lower.Max.x - plane) <= epsilon ? plane - wallOffset : plane + wallOffset;
        } else {
            position.z = Mathf.Abs(lower.Max.z - plane) <= epsilon ? plane - wallOffset : plane + wallOffset;
        }

        GameObject ladderObj = new GameObject("CeilingLadder");
        Ladder ladder = ladderObj.AddComponent<Ladder>();
        ladder.transform.SetParent(generatedRoot, false);
        ladder.transform.localPosition = position;
        ladder.height = heightDifference + ladderExtraHeight;

        // The ladder's width runs along local X. Rotate it so its width follows
        // the horizontal direction of the shared face.
        ladder.rotationY = axis == 0 ? 90f : 0f;
        ladder.GenerateLadder();
        return true;
    }

    private void GenerateCentralPlatforms(Vector3 center, float heightDifference, Vector3 platformSize, float horizontalGap, Material material) {
        GameObject central = GameObject.CreatePrimitive(PrimitiveType.Cube);
        central.name = "Central Platform";
        central.transform.SetParent(generatedRoot, false);
        central.transform.localPosition = center;
        central.transform.localScale = platformSize;
        central.GetComponent<Renderer>().sharedMaterial = finalPlatformMaterial;
        
        Vector3 halfSize = platformSize * 0.5f;
        Vector3 position = center;
        Vector3[] directions = { Vector3.right, Vector3.forward, Vector3.left, Vector3.back };
        Vector3 lastPosition = center;
        Vector3 lastDirection = Vector3.zero;

        int directionIndex = 0;
        int segmentLength = 1;
        int segmentsAtCurrentLength = 0;
        int segmentProgress = 0;
        int platformIndex = 0;

        while (true) {
            position += directions[directionIndex] * (platformSize.x + horizontalGap);
            position.y -= heightDifference;

            bool inside = BoxContained(position - halfSize, position + halfSize, innerMin, innerMax);
            if (!inside) break;

            platformIndex++;
            GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = $"Square Spiral Platform {platformIndex}";
            platform.transform.SetParent(generatedRoot, false);
            platform.transform.localPosition = position;
            platform.transform.localScale = platformSize;
            platform.GetComponent<Renderer>().sharedMaterial = material;

            lastPosition = position;
            lastDirection = directions[directionIndex];

            segmentProgress++;
            if (segmentProgress >= segmentLength) {
                segmentProgress = 0;
                directionIndex = (directionIndex + 1) % directions.Length;
                segmentsAtCurrentLength++;

                // Increase the run length after every two 90-degree turns.
                if (segmentsAtCurrentLength == 2) {
                    segmentLength += turnIncrease;
                    segmentsAtCurrentLength = 0;
                }
            }
        }

        if (platformIndex == 0) return;

        // Place the ladder just beyond the last platform's side.
        float sideExtent = Mathf.Abs(lastDirection.x) > epsilon ? halfSize.x : halfSize.z;
        Vector3 ladderPosition = lastPosition + lastDirection * (sideExtent + 0.5f);

        // Raycast in world space, from above the platform, down to the first collider.
        Vector3 rayOrigin = generatedRoot.TransformPoint(ladderPosition);
        if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, Mathf.Infinity)) {
            Debug.LogWarning("Could not find a surface below the last spiral platform for the ladder.");
            return;
        }
        
        Vector3 hitLocalPosition = generatedRoot.InverseTransformPoint(hit.point);
        float platformTopY = lastPosition.y + halfSize.y;
        float diffY = platformTopY - hitLocalPosition.y;
        if (diffY > minLadderHeight) {
            GameObject ladderObj = new GameObject("PlatformLadder");
            Ladder ladder = ladderObj.AddComponent<Ladder>();
            ladder.transform.SetParent(generatedRoot, false);
            ladder.transform.localPosition = hitLocalPosition;
            ladder.height = diffY + ladderExtraHeight;
            
            // Rotate the ladder so its width follows the platform side.
            ladder.rotationY = lastDirection.x != 0f ? 90f : 0f;
            ladder.GenerateLadder();
        }
    }

    public void SetGameplayActive(Region region, bool active) {
        region.Active = active;
        
        foreach (GameObject obj in region.Objs) {
            if (obj != null) {
                obj.SetActive(active);
            }
        }

        foreach (Edge edge in region.Edges) {
            if (edge.Door != null && edge.RegionA != null && edge.RegionB != null) {
                // For doors, only consider ones that connect two rooms (doors connecting to central cavity always active).
                // The door is active if either neighboring region is.
                edge.Door.SetActive(edge.RegionA.Active || edge.RegionB.Active);
            }
        }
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
            foreach (Region neighbor in curRegion.Neighbors) {
                SetGameplayActive(neighbor, true);
            }
        }
    }

    private void Update() {
        // If no longer in current room, update current room and load in adjacent rooms
        if (curRegion != null && !InRegion(curRegion, player.position)) {
            SetGameplayActive(curRegion, false);
            Region nxtRegion = null;
            foreach (Region neighbor in curRegion.Neighbors) {
                SetGameplayActive(neighbor, false);
                if (InRegion(neighbor, player.position)) {
                    nxtRegion = neighbor;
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
