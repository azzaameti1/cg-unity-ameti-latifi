using UnityEngine;

// A cubic Bezier curve defined by the first 4 child objects (P0..P3).
// Points are calculated with De Casteljau's algorithm (repeated Lerp).
public class BezierPath : MonoBehaviour
{
    [SerializeField] private int gizmoSegments = 40;

    private Vector3 ControlPoint(int index)
    {
        return transform.GetChild(index).position;
    }

    // t goes from 0 (start of curve) to 1 (end of curve)
    public Vector3 GetPoint(float t)
    {
        t = Mathf.Clamp01(t);

        Vector3 p0 = ControlPoint(0);
        Vector3 p1 = ControlPoint(1);
        Vector3 p2 = ControlPoint(2);
        Vector3 p3 = ControlPoint(3);

        // Step 1: blend each neighbouring pair of points
        Vector3 a = Vector3.Lerp(p0, p1, t);
        Vector3 b = Vector3.Lerp(p1, p2, t);
        Vector3 c = Vector3.Lerp(p2, p3, t);

        // Step 2: blend the results
        Vector3 d = Vector3.Lerp(a, b, t);
        Vector3 e = Vector3.Lerp(b, c, t);

        // Step 3: one last blend gives the point on the curve
        return Vector3.Lerp(d, e, t);
    }

    // Draws the curve in the Scene view (not visible in the final game)
    private void OnDrawGizmos()
    {
        if (transform.childCount < 4) return;

        // Control points and the guide lines between them
        Gizmos.color = Color.red;
        for (int i = 0; i < 4; i++)
        {
            Gizmos.DrawSphere(ControlPoint(i), 0.5f);
            if (i < 3) Gizmos.DrawLine(ControlPoint(i), ControlPoint(i + 1));
        }

        // The curve itself
        Gizmos.color = Color.yellow;
        Vector3 previous = GetPoint(0f);
        for (int i = 1; i <= gizmoSegments; i++)
        {
            Vector3 next = GetPoint(i / (float)gizmoSegments);
            Gizmos.DrawLine(previous, next);
            previous = next;
        }
    }
}