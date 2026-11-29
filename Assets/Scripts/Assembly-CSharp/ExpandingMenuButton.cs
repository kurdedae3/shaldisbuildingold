using UnityEngine;
using UnityEngine.EventSystems;

public class ExpandingMenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScaleMultiplier = 1.1f; //this is good when 1.06-1.1
    public float clickScaleMultiplier = 0.95f; // and this like idk (if hover 1.06-1.09 then 1.1, if hover 1.1 and more then 1.11 and bigger numbers
    public float animationSpeed = 10f; //better to keep at 10-12

    private Vector3 _initialScale;
    private Vector3 _targetScale;
    private bool _isInitialized = false;

    void Awake()
    {
        Initialize();
    }

    void OnEnable()
    {
        // Reset scale immediately when the scene starts or object enables
        if (_isInitialized)
        {
            transform.localScale = _initialScale;
            _targetScale = _initialScale;
        }
    }

    void Initialize()
    {
        if (!_isInitialized)
        {
            _initialScale = transform.localScale;
            _targetScale = _initialScale;
            _isInitialized = true;
        }
    }

    void Update()
    {
        // Use unscaledDeltaTime so it works even if the game is paused
        transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, Time.unscaledDeltaTime * animationSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _targetScale = _initialScale * hoverScaleMultiplier;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _targetScale = _initialScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _targetScale = _initialScale * clickScaleMultiplier;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Check if mouse is still over the button when released
        if (eventData.hovered.Contains(gameObject))
            _targetScale = _initialScale * hoverScaleMultiplier;
        else
            _targetScale = _initialScale;
    }
}