using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tswillcheckforrumbleonforfps : MonoBehaviour
{
    void Start()
    { 
    }
    void Update()
    {
        if (PlayerPrefs.GetInt("FPS") == 1)
        {
            this.fpscounter.SetActive(true);
        }
        else
        {
            this.fpscounter.SetActive(false);
        }
    }
    public GameObject fpscounter;
}
