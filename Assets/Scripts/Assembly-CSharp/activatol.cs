using UnityEngine;

public class activatol : MonoBehaviour
{
    [Header("Setup")]
    public GameObject menuObject;
    public float animationSpeed = 12f;

    [Header("Keys")]
    public KeyCode toggleKey = KeyCode.Tab;
    public KeyCode closeKey = KeyCode.Escape;

    private bool _isOpen = false;
    private Vector3 _targetScale = Vector3.zero;

    void Start()
    {
        // Start hidden and at scale zero
        menuObject.transform.localScale = Vector3.zero;
        menuObject.SetActive(false);
    }

    void Update()
    {
        // 1. Check for Input (Toggle with Tab, or Close with Escape)
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleMenu();
        }
        else if (Input.GetKeyDown(closeKey) && _isOpen)
        {
            ToggleMenu();
        }

        // 2. Animate the Scale
        AnimateMenu();
    }

    void ToggleMenu()
    {
        _isOpen = !_isOpen;

        if (_isOpen)
        {
            menuObject.SetActive(true);
            _targetScale = Vector3.one; // Grow to 100%
        }
        else
        {
            _targetScale = Vector3.zero; // Shrink to 0%
        }
    }

    void AnimateMenu()
    {
        // Smoothly move the scale towards the target
        menuObject.transform.localScale = Vector3.Lerp(
            menuObject.transform.localScale,
            _targetScale,
            Time.deltaTime * animationSpeed
        );

        // Optimization: If it's closed and tiny, fully disable it
        if (!_isOpen && menuObject.transform.localScale.x < 0.01f)
        {
            menuObject.SetActive(false);
        }
    }
}