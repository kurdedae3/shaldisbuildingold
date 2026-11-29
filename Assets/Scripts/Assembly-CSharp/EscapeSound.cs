using UnityEngine;

public class EscapeSound : MonoBehaviour
{
    public AudioSource audioSource;

    void Update()
    {
        // Checks if the Escape key was pressed down this frame
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PlaySound();
        }
    }

    void PlaySound()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}