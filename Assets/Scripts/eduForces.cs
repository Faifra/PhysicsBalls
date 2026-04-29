using UnityEngine;

public class eduForces : MonoBehaviour
{
    // -----------------------------
    // Force toggles
    // -----------------------------
    public bool enableGravity = true;
    public bool enableTorque = false;
    public bool enableDrag = true;
    public bool enableWind = true;
    public bool enableBuoyancy = true;

    // -----------------------------
    // Gravity + torque
    // -----------------------------
    public Vector2 gravity = new Vector2(0f, -9.81f);
    public float constantTorque = 0f;

    // -----------------------------
    // Aerodynamic constants
    // -----------------------------
    public float airDensity = 1.23f;      // ρ_air
    public float dragCoefficient = 0.6f;  // Cd

    // Wind
    public float windSpeed = 10f;         // m/s
    public Vector3 windDirection = Vector3.right;
    public float windHeightFactor = 0.2f; // spatial variability

    // -----------------------------
    // Buoyancy parameters
    // -----------------------------
    public float fluidDensity = 997f;     // ρ_fluid (water ≈ 997 kg/m³)
    public float fluidLevelY = 0f;        // y-level of fluid surface

    // -----------------------------
    // Cached rigid bodies
    // -----------------------------
    private eduRigidBody[] bodies;

    void Start()
    {
        bodies = FindObjectsByType<eduRigidBody>();
    }

    void FixedUpdate()
    {
        foreach (var rb in bodies)
        {
            if (rb == null) continue;

            if (enableGravity)
                rb.applyForce(gravity * rb.mass);

            if (enableTorque)
                rb.applyTorque(constantTorque);

            if (enableDrag)
                ApplyDrag(rb);

            if (enableWind)
                ApplyWind(rb);

            if (enableBuoyancy)
                ApplyBuoyancy(rb);
        }
    }

    // ============================================================
    // DRAG FORCE — opposes velocity
    // ============================================================
    void ApplyDrag(eduRigidBody rb)
    {
        var col = rb.GetComponent<eduCircleCollider>();
        if (col == null) return;

        float radius = col.radius;
        float area = Mathf.PI * radius * radius;

        Vector3 v = rb.velocity;
        float speed = v.magnitude;
        if (speed < 0.0001f) return;

        float dragMag =
            0.5f * airDensity * speed * speed * area * dragCoefficient;

        Vector3 dragForce = -v.normalized * dragMag;
        rb.applyForce(dragForce);
    }

    // ============================================================
    // WIND FORCE — with spatial variability
    // ============================================================
    void ApplyWind(eduRigidBody rb)
    {
        var col = rb.GetComponent<eduCircleCollider>();
        if (col == null) return;

        float radius = col.radius;
        float area = Mathf.PI * radius * radius;

        float baseWindForce =
            0.5f * airDensity * windSpeed * windSpeed * area * dragCoefficient;

        float height = rb.transform.position.y;
        float heightMultiplier = 1f + height * windHeightFactor;

        float finalWindForce = baseWindForce * heightMultiplier;

        Vector3 windForce = windDirection.normalized * finalWindForce;
        rb.applyForce(windForce);
    }

    // ============================================================
    // BUOYANCY — upward force for submerged objects
    // ============================================================
    void ApplyBuoyancy(eduRigidBody rb)
    {
        var col = rb.GetComponent<eduCircleCollider>();
        if (col == null) return;

        float radius = col.radius;
        float area = Mathf.PI * radius * radius;

        Vector3 pos = rb.transform.position;
        float bottomY = pos.y - radius;

        // If the bottom of the circle is above the fluid level, no buoyancy
        if (bottomY >= fluidLevelY)
            return;

        // Minimum requirement allows using full circle area for simplicity
        float g = gravity.magnitude; // use same g as gravity
        float buoyancyMag = fluidDensity * g * area;

        Vector2 buoyancyForce = Vector2.up * buoyancyMag;
        rb.applyForce(buoyancyForce);
    }

    void Update()
    {
        if (enableGravity)
        {
            Debug.DrawLine(Vector3.zero, (Vector3)gravity.normalized * 2f, Color.yellow);
        }

        // Optional: visualize fluid level
        Debug.DrawLine(
            new Vector3(-100f, fluidLevelY, 0f),
            new Vector3(100f, fluidLevelY, 0f),
            Color.cyan
        );
    }
}
