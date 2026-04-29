using UnityEngine;

public class eduCollisionDetection : MonoBehaviour
{
    eduCircleCollider[] circles;
    eduPlaneCollider[] planes;

    void Start()
    {
        circles = FindObjectsByType<eduCircleCollider>();
        planes = FindObjectsByType<eduPlaneCollider>();
    }

    void FixedUpdate()
    {
        // --- Circle vs Plane ---
        foreach (var c in circles)
        {
            foreach (var p in planes)
            {
                CirclePlaneCollision(c, p);
            }
        }

        // --- Circle vs Circle ---
        for (int i = 0; i < circles.Length; i++)
        {
            for (int j = i + 1; j < circles.Length; j++)
            {
                CircleCircleCollision(circles[i], circles[j]);
            }
        }
    }

    void CirclePlaneCollision(eduCircleCollider c, eduPlaneCollider p)
    {
        Vector3 planePoint = p.transform.position;
        Vector3 planeNormal = p.transform.up.normalized;

        Vector3 center = c.transform.position;
        float radius = c.radius;

        // Print initial values
        Debug.Log("=== Circle-Plane Collision Debug ===");
        Debug.Log($"Plane Point: {planePoint}");
        Debug.Log($"Plane Normal: {planeNormal}");
        Debug.Log($"Circle Center: {center}");
        Debug.Log($"Circle Radius: {radius}");

        // Signed distance from circle center to plane
        Vector3 centerToPlane = center - planePoint;
        float dist = Vector3.Dot(centerToPlane, planeNormal);

        Debug.Log($"Center to Plane Vector: {centerToPlane}");
        Debug.Log($"Dot Product (Distance): {dist}");

        // Collision?
        if (dist < radius)
        {
            float penetration = radius - dist;
            Debug.Log($"COLLISION DETECTED! dist({dist}) < radius({radius})");
            Debug.Log($"Penetration Depth: {penetration}");

            Vector3 pushVector = planeNormal * penetration;
            Debug.Log($"Push Vector: {pushVector}");

            // Push circle out of plane
            Vector3 oldPosition = c.transform.position;
            c.transform.position += pushVector;
            Debug.Log($"Position Before: {oldPosition}");
            Debug.Log($"Position After: {c.transform.position}");

            // Reflect velocity
            var rb = c.GetComponent<eduRigidBody>();
            if (rb != null)
            {
                Vector3 oldVelocity = rb.velocity;
                float Cr = Mathf.Min(rb.coefficientOfRestitution, p.coefficientOfRestitution);
                rb.velocity = Vector3.Reflect(rb.velocity, planeNormal) * Cr;

                Debug.Log($"Velocity Before: {oldVelocity}");
                Debug.Log($"Velocity After: {rb.velocity}");
                Debug.Log($"Reflection Formula: Reflect({oldVelocity}, {planeNormal})");
            }
            else
            {
                Debug.LogWarning("No eduRigidBody component found on circle!");
            }
        }
        else
        {
            Debug.Log($"NO COLLISION: dist({dist}) >= radius({radius})");
        }

        Debug.Log("=== End Debug ===\n");
    }

    void CircleCircleCollision(eduCircleCollider A, eduCircleCollider B)
    {
        Vector3 posA = A.transform.position;
        Vector3 posB = B.transform.position;

        float rA = A.radius;
        float rB = B.radius;

        Vector3 delta = posB - posA;
        float dist = delta.magnitude;
        float minDist = rA + rB;

        if (dist < minDist)
        {
            Vector3 normal = delta.normalized;
            float penetration = minDist - dist;

            // Push apart
            A.transform.position -= normal * (penetration * 0.5f);
            B.transform.position += normal * (penetration * 0.5f);

            // Simple elastic collision: swap velocities
            var rbA = A.GetComponent<eduRigidBody>();
            var rbB = B.GetComponent<eduRigidBody>();

            Vector3 temp = rbA.velocity;
            rbA.velocity = rbB.velocity;
            rbB.velocity = temp;
        }
    }
}


// This component is responsible for querying and resolving collisions between all eligible colliders. Since static colliders should not collide with each other, this is a matter of querying circles against planes, line segments (VG) and other circles. Here is a suggested design:

// Class Members
// Arrays for different types of colliders (circles etc). See Unity's FindObjectsOfType<>[5].
// Methods
// FixedUpdate()
// Test all circle colliders against all planes
// Test all circle colliders against all other circles
// Test all circle colliders against all line segments (VG)
// Apply collision responses and do overlap correction
// Per collider-type tests:
// CirclePlaneCollision(…)
// CircleCircleCollision(…)
// CircleLineSegmentCollision(…) (VG)
// class Contact – see the Advice section.

// See Section 3 for further guidance on how to resolve collisions. You may consider, for example, to introduce a class Contact that stores and resolves a single point of contact between a pair of colliders.
