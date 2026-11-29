using UnityEngine;

public class LinkOpener : MonoBehaviour
{
    // You can change this URL in the Unity Inspector
    public string urlToOpen = "https://discord.gg/KdgymjbgrZ";

    public void OpenLink()
    {
        // This is the core command that talks to the OS
        Application.OpenURL(urlToOpen);

        Debug.Log("Attempting to open: " + urlToOpen);
    }
}