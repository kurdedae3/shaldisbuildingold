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
        DT,
        Hard,
        Random,
        Speedrun,
        StorywithTimeLimit,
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
        else if (this.currentMode == StartButton.Mode.DT)
        {
            PlayerPrefs.SetString("CurrentMode", "dt");
        }
        else if (this.currentMode == StartButton.Mode.Hard)
        {
            PlayerPrefs.SetString("CurrentMode", "hard");
        }
        else if (this.currentMode == StartButton.Mode.Random)
        {
            PlayerPrefs.SetString("CurrentMode", "random");
        }
        else if (this.currentMode == StartButton.Mode.Speedrun)
        {
            PlayerPrefs.SetString("CurrentMode", "speedrun");
        }
        else if (this.currentMode == StartButton.Mode.StorywithTimeLimit)
        {
            PlayerPrefs.SetString("CurrentMode", "storywithtime");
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
            //if (loadingSlider != null)
            //   loadingSlider.value = progress;
            //if (progressText != null)
            //    progressText.text = Mathf.RoundToInt(progress * 100) + "%";
            yield return null;
        }
    }

    //public Slider loadingSlider;
    //public TextMeshProUGUI progressText;
    public GameObject loadingScreen;
    public Mode currentMode;

}