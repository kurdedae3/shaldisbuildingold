using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x020000C1 RID: 193
public class GameOverScript : MonoBehaviour
{
	public void Start()
	{
		this.mode = PlayerPrefs.GetString("CurrentMode");	
		if (this.mode == "random"|| this.mode == "speedrun" || this.mode =="storywithtime")
        {
            //RenderSettings.skybox.SetFloat("_Rotation", Time.time * 15f);
            RenderSettings.ambientLight = new Color(0.03f, 0.03f, 0.04f);
            this.playerFlashLight.SetActive(true);
            RenderSettings.skybox = TimeOutSkybox;
        }
	}
	public void Update()
	{
		if (this.mode == "random"|| this.mode == "speedrun" || this.mode =="storywithtime")
			RenderSettings.skybox.SetFloat("_Rotation", Time.time * 10f);
		if (this.mode == "random"|| this.mode == "speedrun" || this.mode =="storywithtime")
			RenderSettings.skybox = TimeOutSkybox;
	}

	public void ExitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void RestartGame()
    {
        SceneManager.LoadScene("School");
    }

	private Image image;
	private float delay;
	private float chance;
	public string mode;
    public GameObject playerFlashLight;
    public Material TimeOutSkybox;
}
