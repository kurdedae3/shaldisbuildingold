using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Text;

public class GmodConsole : MonoBehaviour
{
    [Header("UI References")]
    public GameObject consolePanel;          // RawImage object
    public TextMeshProUGUI consoleText;
    public ScrollRect scrollRect;

    private StringBuilder logBuilder = new StringBuilder();

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    public void ToggleConsole()
    {
        consolePanel.SetActive(!consolePanel.activeSelf);
    }

    void HandleLog(string logString, string stackTrace, LogType type)
    {
        string color = "white";

        if (type == LogType.Warning)
            color = "yellow";
        else if (type == LogType.Error || type == LogType.Exception)
            color = "red";

        logBuilder.AppendLine($"<color={color}>[{type}] {logString}</color>");
        consoleText.text = logBuilder.ToString();

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f; // auto scroll down
    }
}