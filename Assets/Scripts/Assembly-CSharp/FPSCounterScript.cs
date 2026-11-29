using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class FPSCounterScript : MonoBehaviour

{
    public void Update()
    {
        if (Time.deltaTime != 0f)
        {
            this.deltaTime += (Time.deltaTime - this.deltaTime) * 0.1f;
            float f = 1f / this.deltaTime;
            this.fpsText.text = "FPS: " + Mathf.Ceil(f).ToString() + " FPS";
        }
    }

    public TextMeshProUGUI fpsText;
    public float deltaTime;
}