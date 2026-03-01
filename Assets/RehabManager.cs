using UnityEngine;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine.UI;

public class RehabManager : MonoBehaviour
{
    [Header("Objects")]
    public BezierPath bezierPath;
    public PlayerSphere playerSphere;
    public GameObject replayPathObject;
    public ToleranceZone toleranceZone;
    [Header("UI")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI accuracyText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI feedbackText;
    public Button startButton;
    public Button nextButton;

    private int currentLevel = 1;
    private float startTime;
    private bool isRunning = false;
    private List<string> sessionData = new List<string>();
    private static int globalAttempt = 0;
    private LineRenderer replayRenderer;

    void Start()
    {
        globalAttempt++;
        sessionData.Add("attempt,level,time,avg_deviation,accuracy,completed");
        nextButton.gameObject.SetActive(false);
        startButton.onClick.AddListener(StartLevel);
        nextButton.onClick.AddListener(NextLevel);

        replayRenderer = replayPathObject.AddComponent<LineRenderer>();
        replayRenderer.startWidth = 0.08f;
        replayRenderer.endWidth = 0.08f;
        replayRenderer.material = new Material(Shader.Find("Sprites/Default"));
        replayRenderer.startColor = Color.yellow;
        replayRenderer.endColor = Color.yellow;
        replayRenderer.enabled = false;

        bezierPath.GeneratePath(currentLevel);
        playerSphere.ResetSphere();
        toleranceZone.GenerateZone();
    }

    void StartLevel()
    {
        startButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);
        replayRenderer.enabled = false;
        feedbackText.text = "Move your mouse to the START of the path!";
        feedbackText.color = Color.yellow;
        StartCoroutine(CountdownStart());
    }

    System.Collections.IEnumerator CountdownStart()
    {
        feedbackText.text = "Starting in 3...";
        yield return new WaitForSeconds(1f);
        feedbackText.text = "Starting in 2...";
        yield return new WaitForSeconds(1f);
        feedbackText.text = "Starting in 1...";
        yield return new WaitForSeconds(1f);
        feedbackText.text = "Follow the path!";
        feedbackText.color = Color.white;
        isRunning = true;
        startTime = Time.time;
        playerSphere.StartMoving();
    }

    void Update()
    {
        if (!isRunning) return;

        float elapsed = Time.time - startTime;
        timerText.text = "Time: " + elapsed.ToString("F1") + "s";

        float deviation = playerSphere.AverageDeviation;
        float accuracy = Mathf.Clamp(100f - (deviation * 50f), 0f, 100f);
        accuracyText.text = "Accuracy: " + accuracy.ToString("F1") + "%";

        if (playerSphere.IsFinished)
        {
            isRunning = false;
            float finalTime = Time.time - startTime;
            float finalAccuracy = Mathf.Clamp(100f - (playerSphere.AverageDeviation * 50f), 0f, 100f);

            feedbackText.text = "Level " + currentLevel + " completed! Accuracy: " + finalAccuracy.ToString("F1") + "%";
            feedbackText.color = finalAccuracy >= 70f ? Color.green : Color.yellow;

            sessionData.Add(globalAttempt + "," + currentLevel + "," + finalTime.ToString("F2") + "," +
                playerSphere.AverageDeviation.ToString("F3") + "," + finalAccuracy.ToString("F1") + ",true");

            ShowReplay();

            if (currentLevel < 8)
                nextButton.gameObject.SetActive(true);
            else
            {
                feedbackText.text = "All levels completed! Final Accuracy: " + finalAccuracy.ToString("F1") + "%";
                SaveData();
            }
        }
    }

    void ShowReplay()
    {
        List<Vector3> recorded = playerSphere.RecordedPath;
        if (recorded.Count == 0) return;

        replayRenderer.enabled = true;
        replayRenderer.positionCount = recorded.Count;
        replayRenderer.SetPositions(recorded.ToArray());
    }

    void NextLevel()
    {
        currentLevel++;
        levelText.text = "Level: " + currentLevel + "/8";
        bezierPath.GeneratePath(currentLevel);
        playerSphere.ResetSphere();
        nextButton.gameObject.SetActive(false);
        startButton.gameObject.SetActive(true);
        feedbackText.text = "";
        replayRenderer.enabled = false;
        toleranceZone.GenerateZone();
    }

    void SaveData()
    {
        string path = Application.persistentDataPath + "/rehab_data.csv";
        if (!File.Exists(path))
            File.WriteAllText(path, "attempt,level,time,avg_deviation,accuracy,completed\n");
        string dataToAppend = "";
        for (int i = 1; i < sessionData.Count; i++)
            dataToAppend += sessionData[i] + "\n";
        File.AppendAllText(path, dataToAppend);
        Debug.Log("Data saved at: " + path);
    }
}