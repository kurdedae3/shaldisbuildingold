using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWonScript : MonoBehaviour
{
    public bool updateExecuted = false;
    public float delay = 100f;
    public string mode;

    private void Start()
    {
        Debug.Log("congratulations, you fucking won" + this.mode);
        this.mode = PlayerPrefs.GetString("CurrentMode");
        if (this.mode == "random")
            PlayerPrefs.SetInt("RandomMode", 1);
        else if (this.mode == "speedrun")
            PlayerPrefs.SetInt("beatspeedrun", 1);
        else if (this.mode == "hardlazy" || this.mode == "hard")
            PlayerPrefs.SetInt("HardModeBeat", 1);
        else if (this.mode == "story")
            PlayerPrefs.SetInt("BeatenAnyMode", 1);
        else if (this.mode == "fast")
            PlayerPrefs.SetInt("fasta", 1);
        PlayerPrefs.Save();
        Debug.Log("Achievement got:" + this.mode);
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
