using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class speed : MonoBehaviour
{
    float timeLeft = 180.0f; // Change the amount of time to however you like.

    public TextMeshProUGUI text;



    void Update()
    {
        timeLeft -= Time.deltaTime;
        text.text = "Time Left: " + Mathf.Round(timeLeft);
      
    }
}