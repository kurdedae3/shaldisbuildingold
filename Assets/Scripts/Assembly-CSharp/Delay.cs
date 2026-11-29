using UnityEngine;
using System.Collections;

public class Delay : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("The object you want to turn on.")]
    public GameObject targetObject;

    [Tooltip("Time in seconds to wait before activation.")]
    public float delayInSeconds = 2.0f;

    [Tooltip("Should it start counting as soon as the scene loads?")]
    public bool activateOnStart = true;

    void Start()
    {
        // Make sure the object is actually off to start with
        if (targetObject != null && activateOnStart)
        {
            targetObject.SetActive(false);
            StartCoroutine(ActivateAfterDelay());
        }
    }

    // This is the "timer" function
    IEnumerator ActivateAfterDelay()
    {
        // Wait for the specified amount of time
        yield return new WaitForSeconds(delayInSeconds);

        // Turn the object on
        if (targetObject != null)
        {
            targetObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("DelayedActivator: No target object assigned!");
        }
    }

    // Use this if you want to trigger the timer via a button or another script
    public void TriggerManualActivation()
    {
        StartCoroutine(ActivateAfterDelay());
    }
}