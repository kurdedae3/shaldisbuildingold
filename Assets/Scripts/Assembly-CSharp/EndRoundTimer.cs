using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndRoundTimer : MonoBehaviour
{
    public float timeLeft; //casz (czas)/time
    public TMP_Text text; //https://gamebanana.com/tuts/13205
    public GameControllerScript gc;
    public string mode;
    public void Start()
    {
        this.mode = PlayerPrefs.GetString("CurrentMode");
        if (this.mode =="random")
            timeLeft = UnityEngine.Random.Range(50, 137);
        else if (this.mode == "speedrun")
            timeLeft = UnityEngine.Random.Range(90, 141);
        else if (this.mode == "storywithtime")
            timeLeft = 192;
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;
        text.text = Mathf.CeilToInt(timeLeft).ToString() + "s"; //sekends
        if(timeLeft < 0)
        {
            gc.ActivateTimeOut();
        }
        if (this.timeLeft == 10)
        {
            this.text.GetComponent<TMP_Text>().color = Color.red;
        }
    }
}
