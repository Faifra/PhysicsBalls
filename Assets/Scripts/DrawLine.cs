using UnityEngine;

public class DrawLine : MonoBehaviour
{
    public Vector2 x0 = Vector2.zero;      // initial position
    public Vector2 v0 = new Vector2(10,10); // initial velocity
    public Vector2 g = new Vector2(0, -9.81f);
    public float duration = 3f;            // how long to draw
    public float step = 0.02f;             // resolution of the line

    void Update()
    {
        Vector2 prev = x0;

        for (float t = step; t < duration; t += step)
        {
            Vector2 next = x0 + v0 * t + 0.5f * g * (t * t);
            Debug.DrawLine(prev, next, Color.yellow);
            prev = next;
        }
    }
}
