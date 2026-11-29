using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class TextSwitcher : MonoBehaviour
{
    [Header("UI Reference")]
    public TextMeshProUGUI textDisplay;

    [Header("Settings")]
    [Tooltip("How long each text stays on screen.")]
    public float timePerText = 2.0f;

    [Tooltip("Add your custom phrases here!")]
    public List<string> phrases = new List<string>();

    private int currentIndex = 0;

    void Start()
    {
        if (phrases.Count > 0 && textDisplay != null)
        {
            StartCoroutine(CycleText());
        }
        else
        {
            Debug.LogWarning("TextSwitcher: Please add phrases and a TextMeshPro component!");
        }
    }

    IEnumerator CycleText()
    {
        while (true) // This keeps the loop running forever
        {
            // Set the current text
            textDisplay.text = phrases[currentIndex];

            // Wait for your chosen time
            yield return new WaitForSeconds(timePerText);

            // Move to the next index, or back to 0 if at the end
            currentIndex = (currentIndex + 1) % phrases.Count;
        }
    }
}