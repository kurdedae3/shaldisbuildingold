using UnityEngine;

public class mapt : MonoBehaviour
{
    public GameObject targetObject;

    void Update()
    {
        // Check for the F1 key press
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (targetObject != null)
            {
                // Get the current state and flip it (true becomes false, false becomes true)
                bool currentState = targetObject.activeSelf;
                targetObject.SetActive(!currentState);
            }
        }
    }
}