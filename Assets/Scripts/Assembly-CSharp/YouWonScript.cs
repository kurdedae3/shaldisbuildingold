using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWonScript : MonoBehaviour
{
    public bool updateExecuted = false;
    public float delay = 10f;

    private void Start()
    {
        PlayerPrefs.SetInt("BeatenAnyMode", 1);
    }

    private void Update()
    {
        if (!updateExecuted)
        {
            delay -= Time.deltaTime;
            if (delay <= 0f)
            {
                SceneManager.LoadSceneAsync("MainMenu");
                updateExecuted = true;
            }
        }
    }
}
