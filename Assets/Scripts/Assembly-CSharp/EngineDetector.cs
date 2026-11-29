using UnityEngine;
using UnityEngine.Rendering; // idk
using TMPro;                // idk

public class EngineDetector : MonoBehaviour
{
    // JUST PUT IT IN INSPECTOR
    public TextMeshProUGUI apiDisplay;

    void Start()
    {
        // This is the specific "Engine Render" detector
        string winner = SystemInfo.graphicsDeviceType.ToString();
        string version = SystemInfo.graphicsDeviceVersion;

        if (apiDisplay != null)
        {
            apiDisplay.text = " " + winner;
        }

        Debug.Log("GRAPHIC API MODE: " + winner);
    }
}