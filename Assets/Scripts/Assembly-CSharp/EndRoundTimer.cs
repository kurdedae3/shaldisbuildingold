using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndRoundTimer : MonoBehaviour
{
    public float timeLeft = 75f; //casz (czas)/time
    public TMP_Text text; //https://gamebanana.com/tuts/13205
    public GameControllerScript gc;

    void Update()
    {
        timeLeft -= Time.deltaTime;
        text.text = Mathf.CeilToInt(timeLeft).ToString() + "s"; //sekends
        if(timeLeft < 0)
        {
            SceneManager.LoadScene("GameOver");
            //if (!hasPlayed && (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D)))
        }
    }
}
