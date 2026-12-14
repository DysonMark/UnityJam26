using UnityEngine;

/// <summary>
/// Idle drift for menu art: gentle bob, sway and tilt around the object's
/// authored pose. Works on a UI RectTransform or a world-space Transform.
/// Put it on the whole title, or on each die if you split the word up.
/// </summary>
[DisallowMultipleComponent]
public class MovingDice : MonoBehaviour
{
    [Header("Bob (vertical)")]
    [SerializeField] private float bobAmount = 6f;
    [SerializeField] private float bobSpeed = 0.8f;

    [Header("Sway (horizontal)")]
    [SerializeField] private float swayAmount = 3f;
    [SerializeField] private float swaySpeed = 0.53f; 

    [Header("Tilt (degrees)")]
    [SerializeField] private float tiltAmount = 1.5f;
    [SerializeField] private float tiltSpeed = 0.67f;

    [Header("Phase")]
    [Tooltip("Seconds of offset. Give each die a different value to make the wave travel along the word.")]
    [SerializeField] private float phaseOffset = 0f;
    [Tooltip("Overrides Phase Offset: derives it from this object's position among its siblings.")]
    [SerializeField] private bool phaseFromSiblingIndex = false;
    [SerializeField] private float phasePerSibling = 0.25f;

    [Header("Timing")]
    [Tooltip("Keep animating while Time.timeScale is 0 (pause menus).")]
    [SerializeField] private bool useUnscaledTime = true;

    private RectTransform _rect;      // null when this is not a UI object
    private Vector3 _startPosition;
    private Vector2 _startAnchored;
    private Quaternion _startRotation;
    private float _phase;

    private void Awake()
    {
        _rect = transform as RectTransform;

        if (_rect != null) 
            _startAnchored = _rect.anchoredPosition;
        else 
            _startPosition = transform.localPosition;

        _startRotation = transform.localRotation;

        _phase = phaseFromSiblingIndex
            ? transform.GetSiblingIndex() * phasePerSibling
            : phaseOffset;
    }

    private void OnEnable()
    {
        // Re-sync so the object never pops when toggled back on.
        Apply(0f);
    }

    private void LateUpdate()
    {
        Apply(useUnscaledTime ? Time.unscaledTime : Time.time);
    }

    private void Apply(float time)
    {
        float t = time + _phase;

        float x = Mathf.Sin(t * swaySpeed * Mathf.PI * 2f) * swayAmount;
        float y = Mathf.Sin(t * bobSpeed * Mathf.PI * 2f) * bobAmount;
        float z = Mathf.Sin(t * tiltSpeed * Mathf.PI * 2f) * tiltAmount;

        if (_rect != null) 
            _rect.anchoredPosition = _startAnchored + new Vector2(x, y);
        else 
            transform.localPosition = _startPosition + new Vector3(x, y, 0f);

        transform.localRotation = _startRotation * Quaternion.Euler(0f, 0f, z);
    }

    private void OnDisable()
    {
        if (_rect != null) 
            _rect.anchoredPosition = _startAnchored;
        else 
            transform.localPosition = _startPosition;

        transform.localRotation = _startRotation;
    }
}
