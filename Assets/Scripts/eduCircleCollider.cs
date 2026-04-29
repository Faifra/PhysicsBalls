using UnityEngine;

public class eduCircleCollider : MonoBehaviour
{
    public float radius;
    public float density = 1f;

    void Start()
    {
        // Compute radius from GameObject scale
        radius = transform.localScale.x * 0.5f;

        // Compute mass (2D disk)
        float area = Mathf.PI * radius * radius;
        float mass = density * area;

        // Compute moment of inertia (solid disk)
        float inertia = 0.5f * mass * radius * radius;

        // Apply to rigidbody
        eduRigidBody rb = GetComponent<eduRigidBody>();
        if (rb != null)
        {
            rb.mass = mass;
            rb.momentOfInertia = inertia;
        }
    }
}
