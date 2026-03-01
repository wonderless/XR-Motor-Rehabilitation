using UnityEngine;
using System.Collections.Generic;

public class BezierPath : MonoBehaviour
{
    public int level = 1;
    public int pointsPerSegment = 50;
    private List<Vector3> pathPoints = new List<Vector3>();
    private LineRenderer lineRenderer;

    public List<Vector3> PathPoints => pathPoints;

    void Awake()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.cyan;
        lineRenderer.endColor = Color.blue;
    }

    public void GeneratePath(int level)
    {
        pathPoints.Clear();
        Vector3[] controlPoints = GetControlPoints(level);

        for (int i = 0; i < controlPoints.Length - 3; i += 3)
        {
            for (int j = 0; j <= pointsPerSegment; j++)
            {
                float t = j / (float)pointsPerSegment;
                Vector3 point = CalculateBezier(t,
                    controlPoints[i],
                    controlPoints[i + 1],
                    controlPoints[i + 2],
                    controlPoints[i + 3]);
                pathPoints.Add(point);
            }
        }

        lineRenderer.positionCount = pathPoints.Count;
        lineRenderer.SetPositions(pathPoints.ToArray());
    }

    Vector3[] GetControlPoints(int level)
    {
        switch (level)
        {
            case 1:
                return new Vector3[]
                {
                new Vector3(-4, 0, 0),
                new Vector3(-2, 2, 0),
                new Vector3(2, 2, 0),
                new Vector3(4, 0, 0)
                };
            case 2:
                return new Vector3[]
                {
                new Vector3(-4, 0, 0),
                new Vector3(-2, 3, 0),
                new Vector3(0, -2, 0),
                new Vector3(2, 3, 0),
                new Vector3(4, 0, 0)
                };
            case 3:
                return new Vector3[]
                {
                new Vector3(-4, 0, 0),
                new Vector3(-3, 3, 0),
                new Vector3(-1, -3, 0),
                new Vector3(1, 3, 0),
                new Vector3(3, -3, 0),
                new Vector3(4, 0, 0)
                };
            case 4:
                return new Vector3[]
                {
                new Vector3(-4, 0, 0),
                new Vector3(-3, -3, 0),
                new Vector3(0, 3, 0),
                new Vector3(3, -3, 0),
                new Vector3(4, 0, 0)
                };
            case 5:
                return new Vector3[]
                {
                new Vector3(-4, 0, 0),
                new Vector3(-3, 3, 0),
                new Vector3(-1, -3, 0),
                new Vector3(1, 3, 0),
                new Vector3(3, -3, 0),
                new Vector3(4, 1, 0)
                };
            case 6:
                return new Vector3[]
                {
                new Vector3(-4, 1, 0),
                new Vector3(-3, -3, 0),
                new Vector3(-1, 3, 0),
                new Vector3(0, -2, 0),
                new Vector3(2, 3, 0),
                new Vector3(4, -1, 0)
                };
            case 7:
                return new Vector3[]
                {
                new Vector3(-4, 0, 0),
                new Vector3(-3, 3, 0),
                new Vector3(-2, -3, 0),
                new Vector3(0, 3, 0),
                new Vector3(2, -3, 0),
                new Vector3(3, 3, 0),
                new Vector3(4, 0, 0)
                };
            case 8:
                return new Vector3[]
                {
                new Vector3(-4, 0, 0),
                new Vector3(-3, -3, 0),
                new Vector3(-2, 3, 0),
                new Vector3(-1, -3, 0),
                new Vector3(0, 3, 0),
                new Vector3(1, -3, 0),
                new Vector3(2, 3, 0),
                new Vector3(4, 0, 0)
                };
            default:
                return new Vector3[]
                {
                new Vector3(-4, 0, 0),
                new Vector3(0, 2, 0),
                new Vector3(0, -2, 0),
                new Vector3(4, 0, 0)
                };
        }
    }

    Vector3 CalculateBezier(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        float u = 1 - t;
        return u * u * u * p0 + 3 * u * u * t * p1 + 3 * u * t * t * p2 + t * t * t * p3;
    }

    public void SetPathColor(Color color)
    {
        lineRenderer.startColor = color;
        lineRenderer.endColor = color;
    }
}