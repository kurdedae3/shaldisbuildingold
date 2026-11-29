using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseControllerScript : MonoBehaviour
{
    private bool gamePaused;

    private AudioSource[] allAudioSources;

    private List<AudioSource> pausedSources = new List<AudioSource>();

    public GameObject pauseMenu;

    public string ExitGameScene;

    private void Update()
    {
        {
            if (!gamePaused)
            {
                PauseGame();
            }
            else
            {
                UnpauseGame();
            }
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        gamePaused = true;
        PauseAllAudio();
        pauseMenu.SetActive(value: true);
    }

    public void UnpauseGame()
    {
        Time.timeScale = 1f;
        gamePaused = false;
        pauseMenu.SetActive(value: false);
        UnpauseAllAudio();
    }

    private void PauseAllAudio()
    {
        pausedSources.Clear();
        allAudioSources = Object.FindObjectsOfType<AudioSource>();
        AudioSource[] array = allAudioSources;
        foreach (AudioSource audioSource in array)
        {
            if (audioSource.isPlaying)
            {
                audioSource.Pause();
                pausedSources.Add(audioSource);
            }
        }
    }

    private void UnpauseAllAudio()
    {
        foreach (AudioSource pausedSource in pausedSources)
        {
            if (pausedSource != null)
            {
                pausedSource.UnPause();
            }
        }
        pausedSources.Clear();
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(ExitGameScene);
    }
}
