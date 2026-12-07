/*
 * Laser.cs
 * Purpose: Builds a laser beam, moves it along an oscillating path, and preserves frozen movement after room completion.
 */

using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Laser : MonoBehaviour {
    [Header("Cylinder Dimensions")]
    [Min(0.01f)] public float length = 5f;
    public Vector3 axis = Vector3.forward;

    [Tooltip("Cylinder radius.")]
    [Min(0.001f)] public float radius = 0.1f;
    public Material material;

    [Header("Movement Path")]
    [Tooltip("Movement direction in world space.")]
    public Vector3 direction = Vector3.up;
    [Tooltip("Maximum distance on either side of the starting position, in world units.")]
    [Min(0f)] public float distance = 10f;

    [Header("Cycle Timing")]
    [Tooltip("Seconds for a complete back-and-forth cycle.")]
    [Min(0.01f)] public float cycleDuration = 2f;
    [Tooltip("Timing offset in seconds. Use different offsets to stagger multiple lasers.")]
    public float timeOffset;

    private Rigidbody body;
    private Vector3 startPosition;
    private float elapsedSeconds;
    private GameObject generatedCylinder;
    private bool generated = false;
    private bool motionFrozen;

    // Retained when room streaming disables and re-enables this GameObject.
    public void FreezeMotion() {
        motionFrozen = true;
    }

    private void Awake() {
        ConfigureRigidbody();
    }

    private void Start() {
        Generate();
    }

    private void FixedUpdate() {
        if (motionFrozen || body == null || generatedCylinder == null) {
            return;
        }
        elapsedSeconds += Time.fixedDeltaTime;
        body.MovePosition(GetOscillationPosition());
    }

    private void ConfigureRigidbody() {
        if (body == null) {
            body = GetComponent<Rigidbody>();
        }
        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
    }

    // Initializes a laser using coordinates local to its parent.
    public void InitializeLocal(Vector3 center, Vector3 laserAxis, float laserLength, Vector3 movementDirection, float movementDistance, float laserRadius) {
        transform.localPosition = center;

        axis = laserAxis;
        length = laserLength;
        radius = laserRadius;
        direction = movementDirection;
        distance = movementDistance;

        ConfigureRigidbody();
        body.position = transform.position; // Rigidbody position is world-space
        Generate();
    }

    // Initializes a laser between endpoints expressed in the same local space as its parent.
    public void InitializeBetweenLocalEndpoints(Vector3 a, Vector3 b, Vector3 movementDirection, float movementDistance, float laserRadius) {
        Vector3 delta = b - a;
        InitializeLocal((a + b) * 0.5f, delta, delta.magnitude, movementDirection, movementDistance, laserRadius);
    }

    // Generates a random oscillation direction perpendicular to the laser axis.
    public void GenRandomDir() {
        Vector3 normal = axis.normalized;
        Vector3 randomDirection = Vector3.ProjectOnPlane(Random.onUnitSphere, normal);
        direction = randomDirection.normalized;
    }

    public void Generate() {
        if (generated) {
            return;
        }
        generated = true;

        ConfigureRigidbody();

        length = Mathf.Max(0.01f, length);
        radius = Mathf.Max(0.001f, radius);

        if (axis.sqrMagnitude < Mathf.Epsilon) {
            axis = Vector3.up;
        }

        if (generatedCylinder != null) {
            Destroy(generatedCylinder);
        }

        body.rotation = Quaternion.identity;

        generatedCylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        generatedCylinder.name = "Generated Laser";
        generatedCylinder.transform.SetParent(transform, false);
        generatedCylinder.transform.localPosition = Vector3.zero;
        generatedCylinder.transform.localRotation = Quaternion.FromToRotation(Vector3.up, axis.normalized);

        // Unity's cylinder primitive is two units tall along its local Y axis.
        generatedCylinder.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);

        Collider primitiveCollider = generatedCylinder.GetComponent<Collider>();
        if (primitiveCollider != null) {
            Destroy(primitiveCollider);
        }

        MeshFilter meshFilter = generatedCylinder.GetComponent<MeshFilter>();
        MeshCollider meshCollider = generatedCylinder.AddComponent<MeshCollider>();
        meshCollider.sharedMesh = meshFilter.sharedMesh;
        meshCollider.convex = true;
        meshCollider.isTrigger = true;

        if (material != null) {
            generatedCylinder.GetComponent<Renderer>().sharedMaterial = material;
        }

        startPosition = body.position;
    }

    private Vector3 GetOscillationPosition() {
        float phase = (elapsedSeconds + timeOffset) * (2f * Mathf.PI / Mathf.Max(0.01f, cycleDuration));

        Vector3 offset = direction.normalized * (Mathf.Sin(phase) * distance);
        return startPosition + offset;
    }
}
