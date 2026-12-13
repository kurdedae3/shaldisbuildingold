using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class YouWonScript : MonoBehaviour
{
    public bool updateExecuted = false;
    public float delay = 10f;
    public string mode;
    public GameObject playerFlashLight;
    public Material TimeOutSkybox;
    public GameObject textgameobj;
    public GameObject textgameobjw;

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
        if (this.mode == "random"|| this.mode == "speedrun" || this.mode =="storywithtime")
        {
            RenderSettings.skybox.SetFloat("_Rotation", Time.time * 15f);
            RenderSettings.ambientLight = new Color(0.03f, 0.03f, 0.04f);
            this.playerFlashLight.SetActive(true);
            RenderSettings.skybox = TimeOutSkybox;
            this.textgameobj.SetActive(true);
            this.textgameobjw.SetActive(false);
        }
    }
}
