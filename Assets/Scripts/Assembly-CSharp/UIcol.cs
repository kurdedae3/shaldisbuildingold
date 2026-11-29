using UnityEngine;
using UnityEngine.UI;

public class UIcol : MonoBehaviour
{
    // These must be dragged in from the Hierarchy!
    public Slider theSlider;
    public Image fillImage;
    public Image backgroundImage;

    // You can set these in the Inspector
    public Color32 fillWhenThree = Color.green;
    public Color32 bgWhenThree = Color.blue;

    // Your specific default colors
    private Color32 fillDefault = new Color32(255, 251, 0, 255); // FFFB00
    private Color32 bgDefault = new Color32(168, 167, 60, 255);   // A8A73C

    void Start()
    {
        // Safety check: Is the slider assigned?
        if (theSlider != null)
        {
            theSlider.onValueChanged.AddListener(CheckValue);
            CheckValue(theSlider.value); // Set initial color
        }
        else
        {
            Debug.LogError("The Slider is NOT assigned in the Inspector!");
        }
    }

    public void CheckValue(float val)
    {
        // Using RoundToInt is better for 'Whole Number' sliders
        if (Mathf.RoundToInt(val) == 3)
        {
            if (fillImage) fillImage.color = fillWhenThree;
            if (backgroundImage) backgroundImage.color = bgWhenThree;
        }
        else
        {
            if (fillImage) fillImage.color = fillDefault;
            if (backgroundImage) backgroundImage.color = bgDefault;
        }
    }
}