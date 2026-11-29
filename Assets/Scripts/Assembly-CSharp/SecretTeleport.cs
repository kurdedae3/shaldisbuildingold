using UnityEngine;
using UnityEngine.SceneManagement;

public class SecretTeleport : MonoBehaviour
{
    private string targetSequence = "7725";
    private string currentInput = "";

    // Set this in the inspector or leave it as the default below
    [SerializeField] private string targetSceneName = "OGMENU";

    // Clears the input if the player stops typing for 2 seconds
    private float timer;
    private float resetTime = 2.0f;

    void Update()
    {
        // Reset the typed string if too much time passes
        if (currentInput.Length > 0)
        {
            timer += Time.deltaTime;
            if (timer > resetTime)
            {
                currentInput = "";
                timer = 0;
            }
        }

        if (Input.anyKeyDown)
        {
            string input = Input.inputString;

            if (!string.IsNullOrEmpty(input))
            {
                currentInput += input;
                timer = 0; // Reset timer on successful key press

                // Keep string length capped
                if (currentInput.Length > targetSequence.Length)
                {
                    currentInput = currentInput.Substring(currentInput.Length - targetSequence.Length);
                }

                // Check for match
                if (currentInput == targetSequence)
                {
                    SceneManager.LoadScene(targetSceneName);
                }
            }
        }
    }
}