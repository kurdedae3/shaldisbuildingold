using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class sTart : MonoBehaviour
{
    // Start is called before the first frame update
    public void Startg()
    {
        StartCoroutine(LoadSceneAsync("School"));
    }   


    IEnumerator LoadSceneAsync(string sceneName)
    {
        if (loadingScreen != null) loadingScreen.SetActive(true);
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        while (!operation.isDone)
        {
            yield return null;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public GameObject loadingScreen;
}
