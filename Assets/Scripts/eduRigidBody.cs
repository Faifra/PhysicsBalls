using UnityEngine;

public class eduRigidBody : MonoBehaviour
{
    public Vector2 position;
    public float rotation;
    public Vector2 velocity;
    public float angularVelocity;
    public Vector2 appliedForce;
    public float appliedTorque;
    public float mass;
    public float momentOfInertia;
    public float coefficientOfRestitution;
    public int skipFrames = 0;
     private int frameCounter = 0;



    void FixedUpdate()
    {
        float baseDt = Time.fixedDeltaTime;

        // Should we skip this frame?
        if (frameCounter < skipFrames)
        {
            frameCounter++;

            // Even when skipping, we MUST reset accumulators
            appliedForce = Vector2.zero;
            appliedTorque = 0f;

            return;
            
        }

        // This is the update frame
        frameCounter = 0;

        // Effective timestep = (skipFrames + 1) * baseDt
        float dt = (skipFrames + 1) * baseDt;

        // --- Integration (semi-implicit Euler) ---

        // Linear
        velocity += (appliedForce / mass) * dt;
        position += velocity * dt;

        // Angular
        angularVelocity += (appliedTorque / momentOfInertia) * dt;
        rotation += angularVelocity * dt;

        // Reset accumulators
        appliedForce = Vector2.zero;
        appliedTorque = 0f;

        // Sync to Transform
        transform.position = position;
        transform.rotation = Quaternion.Euler(0, 0, rotation * Mathf.Rad2Deg);
    }

public void applyForce(Vector2 f)
{
    appliedForce += f;
                                Debug.Log("hej");
}

public void applyTorque(float t)
{
    appliedTorque += t;
}

public void applyImpulse(Vector2 j)
{
    velocity += j / mass;
}

}


// Class members
// (Position and rotation – from the Transform component)
// Velocity (Vector2)
// Angular velocity (float)
// Accumulators for applied forces, F (Vector2), and torques, T (float)
// Mass and moment of inertia (float) – these are computed by a collider
// Coefficient of restitution, Cr (float)
// Skip frames (int) – will be explained later

// Class methods
// FixedUpdate()
// Use semi-implicit (symplectic) Euler to step linear and angular state of the rigid body (and Transform) forward dt seconds.
// Resets F and T to zero.
// applyForce(Vector2 f)
// Add f to the force accumulator, F.
// applyTorque(float t)
// Add t to the torque accumulator, T.
// applyImpulse(Vector2 j)
// Optionally when applying response impulses
