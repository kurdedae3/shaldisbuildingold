using System.Collections;
using UnityEngine;

public class Scroll : MonoBehaviour
{
    public Animator animator;

    private void Update()
    {
        if (Input.GetAxis("Mouse ScrollWheel") != 0f)
        {
            PlayScrollAnimation();
        }
        for (KeyCode keyCode = KeyCode.Alpha1; keyCode <= KeyCode.Alpha9; keyCode++)
        {
            if (Input.GetKeyDown(keyCode))
            {
                PlayScrollAnimation();
                break;
            }
        }
    }

    private void PlayScrollAnimation()
    {
        if (animator != null)
        {
            animator.Play("Scroll");
        }
        else
        {
            Debug.LogWarning("Animator not assigned!");
        }
    }
}
