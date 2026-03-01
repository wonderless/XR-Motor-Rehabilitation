using UnityEngine;

public class ToleranceZone : MonoBehaviour
{
    public BezierPath bezierPath;
    public float toleranceRadius = 0.5f;
    private LineRenderer[] rings;

    public void GenerateZone()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        int ringCount = 20;
        rings = new LineRenderer[ringCount];

        for (int i = 0; i < bezierPath.PathPoints.Count; i += bezierPath.PathPoints.Count / ringCount)
        {
            if (i >= bezierPath.PathPoints.Count) break;

            GameObject ring = new GameObject("Ring_" + i);
            ring.transform.parent = transform;

            LineRenderer lr = ring.AddComponent<LineRenderer>();
            lr.startWidth = 0.03f;
            lr.endWidth = 0.03f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = new Color(0f, 1f, 1f, 0.2f);
            lr.endColor = new Color(0f, 1f, 1f, 0.2f);
            lr.loop = true;

            int segments = 16;
            lr.positionCount = segments;

            Vector3 center = bezierPath.PathPoints[i];
            for (int j = 0; j < segments; j++)
            {
                float angle = j * 2 * Mathf.PI / segments;
                lr.SetPosition(j, center + new Vector3(
                    Mathf.Cos(angle) * toleranceRadius,
                    Mathf.Sin(angle) * toleranceRadius,
                    0));
            }
        }
    }
}