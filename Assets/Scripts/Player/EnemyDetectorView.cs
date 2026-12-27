using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemyDetectorView : MonoBehaviour
{
    private const float DiameterFactor = 2f;
    private const float MinFadeDuration = 0.0001f;

    [SerializeField] private EnemyDetector _detector;
    [SerializeField] private SpriteRenderer _circle;
    [SerializeField] private PlayerShooter _playerShooter;
    [SerializeField] private float _rotationSpeed = 15f;
    [SerializeField] private float _fadeDuration = 0.15f;

    private Color _baseColor;
    private float _visibility = 1f;

    private void Awake()
    {
        if (_detector == null)
        {
            Debug.LogError($"[{nameof(EnemyDetectorView)}] {nameof(_detector)} не назначен в Inspector.", this);
            return;
        }

        if (_circle == null)
        {
            Debug.LogError($"[{nameof(EnemyDetectorView)}] {nameof(_circle)} не назначен в Inspector.", this);
            return;
        }

        if (_playerShooter == null)
            Debug.LogError($"[{nameof(EnemyDetectorView)}] {nameof(_playerShooter)} не назначен в Inspector.", this);

        _baseColor = _circle.color;
        FitToDetectorRadius();
    }

    private void OnEnable()
    {
        if (_detector != null)
            _detector.RadiusChanged += FitToDetectorRadius;

        _visibility = _playerShooter != null && _playerShooter.IsAiming ? 0f : 1f;
        ApplyVisibility();
    }

    private void Update()
    {
        if (_circle == null)
            return;

        _circle.transform.Rotate(0f, 0f, _rotationSpeed * Time.deltaTime, Space.Self);
        UpdateVisibility();
    }

    private void OnDisable()
    {
        if (_detector != null)
            _detector.RadiusChanged -= FitToDetectorRadius;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        FitToDetectorRadius();
    }
#endif

    [ContextMenu("Fit To Detector Radius")]
    public void FitToDetectorRadius()
    {
        if (_detector == null || _circle == null || _circle.sprite == null)
            return;

        Transform circleTransform = _circle.transform;
        float spriteWidth = _circle.sprite.bounds.size.x;

        if (spriteWidth <= 0f)
            return;

        Transform parent = circleTransform.parent;
        float parentScale = parent != null ? Mathf.Abs(parent.lossyScale.x) : 1f;

        if (parentScale <= Mathf.Epsilon)
            parentScale = 1f;

        float targetWidth = _detector.Radius * DiameterFactor;
        float localScale = targetWidth / (spriteWidth * parentScale);

        circleTransform.localScale = Vector3.one * localScale;
    }

    private void UpdateVisibility()
    {
        float targetVisibility = _playerShooter != null && _playerShooter.IsAiming ? 0f : 1f;
        float fadeSpeed = Time.deltaTime / Mathf.Max(MinFadeDuration, _fadeDuration);

        _visibility = Mathf.MoveTowards(_visibility, targetVisibility, fadeSpeed);
        ApplyVisibility();
    }

    private void ApplyVisibility()
    {
        if (_circle == null)
            return;

        Color color = _baseColor;
        color.a *= _visibility;
        _circle.color = color;
        _circle.enabled = _visibility > 0f;
    }
}
