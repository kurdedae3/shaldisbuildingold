using UnityEngine;
using TMPro; // Required for TextMeshPro
using System; // Required for Environment

public class DisplayUsername : MonoBehaviour
{
    private TextMeshProUGUI textElement;

    void Start()
    {
        // Get the TextMeshPro component on this GameObject
        textElement = GetComponent<TextMeshProUGUI>();

        // Fetch the Windows OS username
        string windowsName = Environment.UserName;

        // Display it
        if (textElement != null)
        {
            textElement.text = " " + windowsName;
        }
        else
        {
            Debug.LogError("No TextMeshPro component found on this object!");
        }
    }
}