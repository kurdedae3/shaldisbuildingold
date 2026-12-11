using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TimeOutTimer : MonoBehaviour
{
    public float timeLeft; //casz (czas)/time
    public TMP_Text text; //https://gamebanana.com/tuts/13205
    //public GameControllerScript gc;
    public string mode;
    public void Start()
    {
        this.mode = PlayerPrefs.GetString("CurrentMode");
        if (this.mode =="random")
            timeLeft = UnityEngine.Random.Range(20, 51);
        else if (this.mode == "speedrun")
            timeLeft = UnityEngine.Random.Range(11, 61);
        
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;
        text.text = Mathf.CeilToInt(timeLeft).ToString() + "s"; //sekends
        if(timeLeft < 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}
