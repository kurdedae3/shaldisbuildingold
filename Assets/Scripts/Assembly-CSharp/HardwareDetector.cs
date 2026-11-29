using UnityEngine;
using TMPro;

public class HardwareDetector : MonoBehaviour
{
    public TextMeshProUGUI displayUI;

    void Start()
    {
        string specs = "--- Hardware Specs ---\n";
        specs += "GPU: " + SystemInfo.graphicsDeviceName + "\n";
        specs += "VRAM: " + SystemInfo.graphicsMemorySize + " MB\n";
        specs += "CPU: " + SystemInfo.processorType + "\n";
        specs += "RAM: " + SystemInfo.systemMemorySize + " MB\n";
        specs += "OS: " + SystemInfo.operatingSystem;

        // This puts the text on the screen
        if (displayUI != null)
        {
            displayUI.text = specs;
        }
        else
        {
            Debug.LogError("Please drag the Text (TMP) object into the Display UI slot!");
        }
    }
}