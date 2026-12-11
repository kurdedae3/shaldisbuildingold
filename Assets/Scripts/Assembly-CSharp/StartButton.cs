using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class StartButton : MonoBehaviour
{
    public enum Mode
    {
        Story,
        Endless,
        Fast,
        Training,
        Cas,
        DT,
        HideNSeek,
        RUSH,
        Hard,
        HardLazy,
        Random,
        Speedrun,
    }

    public void StartGame()
    {
        if (this.currentMode == StartButton.Mode.Story)
        {
            PlayerPrefs.SetString("CurrentMode", "story");
        }
        else if (this.currentMode == StartButton.Mode.Endless)
        {
            PlayerPrefs.SetString("CurrentMode", "endless");
        }
        else if (this.currentMode == StartButton.Mode.Fast)
        {
            PlayerPrefs.SetString("CurrentMode", "fast");
        }
        else if (this.currentMode == StartButton.Mode.Training)
        {
            PlayerPrefs.SetString("CurrentMode", "train");
        }
        else if (this.currentMode == StartButton.Mode.Cas)
        {
            PlayerPrefs.SetString("CurrentMode", "casmode");
        }
        else if (this.currentMode == StartButton.Mode.DT)
        {
            PlayerPrefs.SetString("CurrentMode", "dt");
        }
        else if (this.currentMode == StartButton.Mode.HideNSeek)
        {
            PlayerPrefs.SetString("CurrentMode", "hns");
        }
        else if (this.currentMode == StartButton.Mode.RUSH) //copied from newest cs2 update, it does resemble it.
        {
            PlayerPrefs.SetString("CurrentMode", "rush");
        }
        else if (this.currentMode == StartButton.Mode.Hard)
        {
            PlayerPrefs.SetString("CurrentMode", "hard");
        }
        else if (this.currentMode == StartButton.Mode.HardLazy)
        {
            PlayerPrefs.SetString("CurrentMode", "hardlazy");
        }
        else if (this.currentMode == StartButton.Mode.Random)
        {
            PlayerPrefs.SetString("CurrentMode", "random");
        }
        else if (this.currentMode == StartButton.Mode.Speedrun)
        {
            PlayerPrefs.SetString("CurrentMode", "speedrun");
        }
        StartCoroutine(LoadSceneAsync("School"));
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        if (loadingScreen != null) loadingScreen.SetActive(true);
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            if (loadingSlider != null)
                loadingSlider.value = progress;
            if (progressText != null)
                progressText.text = Mathf.RoundToInt(progress * 100) + "%";
            yield return null;
        }
    }

    public Slider loadingSlider;
    public TextMeshProUGUI progressText;
    public GameObject loadingScreen;
    public Mode currentMode;

}