using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class StaminaIconManager : MonoBehaviour
{
    public Slider staminaSlider; // Drag your stamina slider here
    public List<RawImage> staminaIcons; // Drag your 10 RawImages here

    void Update()
    {
        float currentVal = staminaSlider.value; // e.g., 39.3

        for (int i = 0; i < staminaIcons.Count; i++)
        {
            // Each icon covers a 10-point range (0-10, 10-20, etc.)
            // If the slider is 39.3, icons 0, 1, 2, and 3 stay ON.
            if (currentVal > (i * 10))
            {
                staminaIcons[i].enabled = true;
            }
            else
            {
                staminaIcons[i].enabled = false;
            }
        }
    }
}