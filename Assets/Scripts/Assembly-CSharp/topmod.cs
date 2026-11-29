using System.Collections;
using UnityEngine;

public class topmod : MonoBehaviour
{
    public GameObject targetObject;

    void Update()
    {
        // My fucking brain is so small that I can't even remember keybinds for my own fucking mod, LEFT ALT RETARD LEFT!!!1!!1!!1 <--- (message for me)RAAAAAAAAAAAAAAAAAAAH
        if (Input.GetKeyDown(KeyCode.LeftAlt))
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