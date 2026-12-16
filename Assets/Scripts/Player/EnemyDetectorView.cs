using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemyDetectorView : MonoBehaviour
{
    private const float DiameterFactor = 2f;

    [SerializeField] private EnemyDetector _detector;
    [SerializeField] private SpriteRenderer _circle;
    [SerializeField] private float _rotationSpeed = 15f;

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

        FitToDetectorRadius();
    }

    private void OnEnable()
    {
        if (_detector != null)
            _detector.RadiusChanged += FitToDetectorRadius;
    }

    private void Update()
    {
        if (_circle == null)
            return;

        _circle.transform.Rotate(0f, 0f, _rotationSpeed * Time.deltaTime, Space.Self);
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
}
