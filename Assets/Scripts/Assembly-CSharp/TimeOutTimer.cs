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
            timeLeft = UnityEngine.Random.Range(49, 132);
        else if (this.mode == "speedrun")
            timeLeft = UnityEngine.Random.Range(53, 158);
        else if (this.mode == "storywithtime")
            timeLeft = UnityEngine.Random.Range(70, 181); //just so its 169, gfunneh numbah
        
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;
        text.text = Mathf.CeilToInt(timeLeft).ToString() + "s"; //sekends
        if(timeLeft < 0)
        {
            SceneManager.LoadScene("GameOver");
        }
        if (this.timeLeft == 10)
        {
            this.text.GetComponent<TMP_Text>().color = Color.red;
        }
    }
}
