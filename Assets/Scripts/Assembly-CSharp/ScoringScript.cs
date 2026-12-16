using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoringScript : MonoBehaviour
{

    // Update is called once per frame
    private void Update()
    {
			this.scoreTxt.text = "" + scoreInt;
    }
	
	public void AddScore(int amount)
	{
		scoreInt += amount;
	}
	

    public int scoreInt;

    public TMP_Text scoreTxt;
	
	private int amount;
}
