using UnityEngine;

public class bigahhmap : MonoBehaviour
{
    public GameObject targetObject;

    void Update()
    {
        // Check for the F1 key press
        if (Input.GetKeyDown(KeyCode.M))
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