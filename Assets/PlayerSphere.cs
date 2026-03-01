using UnityEngine;
using System.Collections.Generic;

public class PlayerSphere : MonoBehaviour
{
    public BezierPath bezierPath;
    public float toleranceRadius = 0.5f;

    private bool isMoving = false;
    private List<Vector3> recordedPath = new List<Vector3>();
    private float totalDeviation = 0f;
    private int deviationSamples = 0;
    private Material sphereMaterial;
    private Camera mainCamera;

    public bool IsFinished { get; private set; }
    public float AverageDeviation => deviationSamples > 0 ? totalDeviation / deviationSamples : 0f;
    public List<Vector3> RecordedPath => recordedPath;

    void Start()
    {
        sphereMaterial = GetComponent<Renderer>().material;
        mainCamera = Camera.main;
    }

    public void StartMoving()
    {
        isMoving = true;
        IsFinished = false;
        recordedPath.Clear();
        totalDeviation = 0f;
        deviationSamples = 0;

        if (bezierPath.PathPoints.Count > 0)
            transform.position = bezierPath.PathPoints[0];
    }

    void Update()
    {
        if (!isMoving) return;

        // Mover la esfera con el mouse
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.forward, Vector3.zero);
        float distance;
        if (plane.Raycast(ray, out distance))
        {
            Vector3 mousePos = ray.GetPoint(distance);
            transform.position = Vector3.Lerp(transform.position, mousePos, Time.deltaTime * 10f);
        }

        recordedPath.Add(transform.position);

        // Calcular desviacion de la trayectoria
        float deviation = Vector3.Distance(transform.position, GetClosestPointOnPath());
        totalDeviation += deviation;
        deviationSamples++;

        // Cambiar color segun precision
        if (deviation <= toleranceRadius)
            sphereMaterial.color = Color.green;
        else if (deviation <= toleranceRadius * 2)
            sphereMaterial.color = Color.yellow;
        else
            sphereMaterial.color = Color.red;

        // Detectar si llego al final
        Vector3 lastPoint = bezierPath.PathPoints[bezierPath.PathPoints.Count - 1];
        if (Vector3.Distance(transform.position, lastPoint) < 0.3f)
        {
            isMoving = false;
            IsFinished = true;
        }
    }

    Vector3 GetClosestPointOnPath()
    {
        Vector3 closest = bezierPath.PathPoints[0];
        float minDist = float.MaxValue;
        foreach (Vector3 p in bezierPath.PathPoints)
        {
            float d = Vector3.Distance(transform.position, p);
            if (d < minDist) { minDist = d; closest = p; }
        }
        return closest;
    }

    public void ResetSphere()
    {
        isMoving = false;
        IsFinished = false;
        recordedPath.Clear();
        totalDeviation = 0f;
        deviationSamples = 0;
        if (bezierPath.PathPoints.Count > 0)
            transform.position = bezierPath.PathPoints[0];
        if (sphereMaterial != null)
            sphereMaterial.color = Color.white;
    }
}