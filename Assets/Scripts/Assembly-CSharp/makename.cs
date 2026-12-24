using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class makename : MonoBehaviour // yes i know this name makes no fucking sense
{
    public enum Mode
    {
        Story,
        Endless,
        Fast,
        DT,
        Hard,
        Random,
        Speedrun,
        UltraHard,
        FastHard,
        Explorer,
    }
    public void PickStory()
    {
        this.currentMode = Mode.Story;
        PlayerPrefs.SetString("CurrentMode", "story");
        PlayerPrefs.Save();
    }

    public void PickEndless()
    {
        this.currentMode = Mode.Endless;
        PlayerPrefs.SetString("CurrentMode", "endless");
        PlayerPrefs.Save();
    }

    public void PickFast()
    {
        this.currentMode = Mode.Fast;
        PlayerPrefs.SetString("CurrentMode", "fast");
        PlayerPrefs.Save();
    }

    public void PickDT()
    {
        this.currentMode = Mode.DT;
        PlayerPrefs.SetString("CurrentMode", "dt");
        PlayerPrefs.Save();
    }

    public void PickHard()
    {
        this.currentMode = Mode.Hard;
        PlayerPrefs.SetString("CurrentMode", "hard");
        PlayerPrefs.Save();
    }

    public void PickRandom()
    {
        this.currentMode = Mode.Random;
        PlayerPrefs.SetString("CurrentMode", "random");
        PlayerPrefs.Save();
    }

    public void PickSpeedrun()
    {
        this.currentMode = Mode.Speedrun;
        PlayerPrefs.SetString("CurrentMode", "speedrun");
        PlayerPrefs.Save();
    }

    public void PickStorywithTimeLimit()
    {
        this.currentMode = Mode.UltraHard;
        PlayerPrefs.SetString("CurrentMode", "ultrahard");
        PlayerPrefs.Save();
    }

    public void PickFastHard()
    {
        this.currentMode = Mode.FastHard;
        PlayerPrefs.SetString("CurrentMode", "fasthard");
        PlayerPrefs.Save();
    }

    public void PickExplorer()
    {
        this.currentMode = Mode.Explorer;
        PlayerPrefs.SetString("CurrentMode", "explorer");
        PlayerPrefs.Save();
    }

    public void StartGame()
    {
        if (this.currentMode == Mode.Story)
        {
            PlayerPrefs.SetString("CurrentMode", "story");
        }
        else if (this.currentMode == Mode.Endless)
        {
            PlayerPrefs.SetString("CurrentMode", "endless");
        }
        else if (this.currentMode == Mode.Fast)
        {
            PlayerPrefs.SetString("CurrentMode", "fast");
        }
        else if (this.currentMode == Mode.DT)
        {
            PlayerPrefs.SetString("CurrentMode", "dt");
        }
        else if (this.currentMode == Mode.Hard)
        {
            PlayerPrefs.SetString("CurrentMode", "hard");
        }
        else if (this.currentMode == Mode.Random)
        {
            PlayerPrefs.SetString("CurrentMode", "random");
        }
        else if (this.currentMode == Mode.Speedrun)
        {
            PlayerPrefs.SetString("CurrentMode", "speedrun");
        }
        else if (this.currentMode == Mode.UltraHard)
        {
            PlayerPrefs.SetString("CurrentMode", "ultrahard");
        }
        else if (this.currentMode == Mode.FastHard)
        {
            PlayerPrefs.SetString("CurrentMode", "fasthard");
        }
        else if (this.currentMode == Mode.Explorer)
        {
            PlayerPrefs.SetString("CurrentMode", "explorer");
        }
        PlayerPrefs.Save();
        StartCoroutine(LoadSceneAsync("School"));
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        if (loadingScreen != null)
        {
            loadingScreen.SetActive(true);
        }
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        while (!operation.isDone)
        {
            yield return null;
        }
    }

    public GameObject loadingScreen;
    public Mode currentMode;
}