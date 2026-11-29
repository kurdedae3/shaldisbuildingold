using UnityEngine;
using TMPro; // Use 'using UnityEngine.UI;' if using the old Text component

public class Platformdet : MonoBehaviour
{
    public TextMeshProUGUI statusText; // Drag your UI Text object here in the Inspector

    void Start()
    {
        DisplayPlatformDetails();
    }

    void DisplayPlatformDetails()
    {
        string displayString = "";

#if UNITY_EDITOR
        displayString = "Unity Editor";
#else
            // SystemInfo.operatingSystem gives you the specific version (e.g., Windows 10 (10.0.19045) 64bit)
            displayString = $"OS: {SystemInfo.operatingSystem}";
#endif

        if (statusText != null)
        {
            statusText.text = displayString;
        }
        else
        {
            Debug.LogWarning("PlatformDisplay: No Text component assigned!");
            Debug.Log(displayString);
        }
    }
}