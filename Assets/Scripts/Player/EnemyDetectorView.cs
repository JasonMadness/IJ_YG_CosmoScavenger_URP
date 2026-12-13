using UnityEngine;

/// <summary>
/// Подгоняет визуальный круг под радиус EnemyDetector и медленно вращает его.
/// Радиус берётся из EnemyDetector, чтобы не дублировать настройку в двух местах.
/// </summary>
[DisallowMultipleComponent]
public sealed class EnemyDetectorView : MonoBehaviour
{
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

    private void OnDisable()
    {
        if (_detector != null)
            _detector.RadiusChanged -= FitToDetectorRadius;
    }

    private void Update()
    {
        if (_circle == null)
            return;

        // Круг лежит на земле (повёрнут на -90° по X), поэтому его локальная Z —
        // это нормаль плоскости: вращение вокруг неё крутит спрайт вокруг центра.
        _circle.transform.Rotate(0f, 0f, _rotationSpeed * Time.deltaTime, Space.Self);
    }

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

        float targetWidth = _detector.Radius * 2f;
        float localScale = targetWidth / (spriteWidth * parentScale);

        circleTransform.localScale = Vector3.one * localScale;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        FitToDetectorRadius();
    }
#endif
}
