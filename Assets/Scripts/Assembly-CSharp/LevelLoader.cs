using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    public GameObject loadingScreen; // Drag your 'LoadScreen' object here
    public Slider slider;           // Drag your UI Slider here

    public void LoadStoryMode()
    {
        // "School" is the standard scene name in the Porky decompile
        StartCoroutine(LoadAsynchronously("School"));
    }

    IEnumerator LoadAsynchronously(string sceneName)
    {
        loadingScreen.SetActive(true);
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            // progress goes 0 to 0.9, so we normalize it to 1
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            slider.value = progress;
            yield return null;
        }
    }
}