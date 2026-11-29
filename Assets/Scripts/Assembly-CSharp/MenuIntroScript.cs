using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class MenuIntroScript : MonoBehaviour
{
    public GameObject Picture1;
    public GameObject Background;

    void Start()
    {
        StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        yield return new WaitForSeconds(6);
        this.Picture1.SetActive(false);
        this.Background.SetActive(false);
    }
}