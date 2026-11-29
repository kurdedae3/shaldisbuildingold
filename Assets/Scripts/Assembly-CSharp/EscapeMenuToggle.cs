using UnityEngine;

public class EscapeMenuToggle : MonoBehaviour
{
    public GameObject menuObject; // Drag your Menu UI panel here
    public AudioSource audioSource; // Drag your sound here

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

    void ToggleMenu()
    {
        if (menuObject != null)
        {
            // The '!' operator flips the current active state
            bool isActive = menuObject.activeSelf;
            menuObject.SetActive(!isActive);

            // Play the sound feedback
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }
}