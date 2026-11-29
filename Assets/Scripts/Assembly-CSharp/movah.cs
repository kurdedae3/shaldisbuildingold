using UnityEngine;
using System.Collections;

public class movah : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveDistanceX = 5.0f; // How far to move
    public float duration = 2.0f;      // How long the move takes
    public float startDelay = 1.0f;    // Delay before movement begins

    [Header("Options")]
    public bool moveOnStart = true;

    void Start()
    {
        if (moveOnStart)
        {
            StartCoroutine(MoveRoutine());
        }
    }

    IEnumerator MoveRoutine()
    {
        // 1. Wait for the initial delay
        yield return new WaitForSeconds(startDelay);

        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + new Vector3(moveDistanceX, 0, 0);
        float elapsed = 0;

        // 2. Smoothly interpolate position over time
        while (elapsed < duration)
        {
            // Calculate progress (0.0 to 1.0)
            float t = elapsed / duration;

            // Apply a simple "SmoothStep" for a more natural feel (optional)
            t = t * t * (3f - 2f * t);

            transform.position = Vector3.Lerp(startPosition, targetPosition, t);

            elapsed += Time.deltaTime;
            yield return null; // Wait for the next frame
        }

        // 3. Ensure it lands exactly at the target
        transform.position = targetPosition;
    }
}