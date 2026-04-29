using UnityEngine;

public class eduPlaneCollider : MonoBehaviour
{
    public float planeSize = 30f;
    public float normalLength = 2f;

    public float coefficientOfRestitution = 1f;


    public Color planeColor = Color.purple;
    public Color normalColor = Color.red;

void Update()
{
    Vector3 p = transform.position;
    Vector3 n = transform.up.normalized;
    Vector3 t = transform.right.normalized;   // tangent direction in the plane

    // Draw plane line
    Debug.DrawLine(p - t * planeSize, p + t * planeSize, planeColor);

    // Draw normal
    Debug.DrawLine(p, p + n * normalLength, normalColor);
}

}



// A plane collider is defined by a position and a normal direction. 
//It defines a half-space with an inside- and an outside-part. 
//The normal points outward from the half-space. Both position and 
// normal can be derived from the Transform component. 

// A plane collider can be visualized e.g. using debug lines[11] or using Unity's Line Renderer component[10]. 

// Suggested class design:

// Class members
// (Position – from the Transform component)
// (Normal – from the Transform component)
// Class methods
// Update()
// (Draw debug lines indicating the plane's location and direction).
