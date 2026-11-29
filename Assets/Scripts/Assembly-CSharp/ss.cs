using TMPro;
using UnityEngine;

public class ss : MonoBehaviour
{
    public int scoreInt;

    public TMP_Text scoreTxt;

    public int amount;

    public void Update()
    {
        scoreTxt.text = "Score:" + scoreInt;
    }

    public void AddScore(int amount)
    {
        scoreInt += amount;
    }
}
