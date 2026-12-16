using TMPro;
using UnityEngine;

public sealed class DamageNumber : MonoBehaviour
{
    private const float Lifetime = 0.75f;
    private const float RiseDistance = 1.1f;
    private const float HorizontalSpread = 0.3f;
    private const float FadeStart = 0.55f;
    private const float PunchDuration = 0.16f;
    private const float StartScale = 0.65f;
    private const float PunchScale = 1.2f;
    private const float RiseExponent = 3f;
    private const float PunchRecoveryDurationFactor = 2f;
    private const float MinVerticalSpread = -0.05f;
    private const float MaxVerticalSpread = 0.1f;
    private const float FullCircleRadians = Mathf.PI * 2f;

    private TextMeshPro _text;
    private Camera _camera;
    private float _baseScale;
    private float _elapsed;
    private Vector3 _startPosition;
    private Color _color;

    private void Awake()
    {
        if (_text == null)
            _text = GetComponent<TextMeshPro>();
    }

    private void LateUpdate()
    {
        _elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(_elapsed / Lifetime);

        float rise = 1f - Mathf.Pow(1f - progress, RiseExponent);
        transform.position = _startPosition + Vector3.up * (RiseDistance * rise);

        float scale = progress < PunchDuration
            ? Mathf.Lerp(StartScale, PunchScale, progress / PunchDuration)
            : Mathf.Lerp(PunchScale, 1f, Mathf.InverseLerp(PunchDuration, PunchDuration * PunchRecoveryDurationFactor, progress));

        transform.localScale = Vector3.one * (_baseScale * scale);

        if (_camera == null)
            _camera = Camera.main;

        if (_camera != null)
            transform.rotation = _camera.transform.rotation;

        if (_text != null)
        {
            float alpha = progress < FadeStart
                ? 1f
                : 1f - Mathf.InverseLerp(FadeStart, 1f, progress);

            _text.color = new Color(_color.r, _color.g, _color.b, alpha);
        }

        if (progress >= 1f)
            DamageNumberSpawner.Release(this);
    }

    public void Initialize(TextMeshPro text, float baseScale)
    {
        _text = text;
        _baseScale = baseScale;
    }

    public void Play(Vector3 position, int damage, Color color)
    {
        _elapsed = 0f;
        _color = color;
        _camera = Camera.main;
        _startPosition = position + GetSpread();
        transform.position = _startPosition;
        transform.localScale = Vector3.one * (_baseScale * StartScale);

        if (_text == null)
            return;

        _text.text = damage.ToString();
        _text.color = color;
    }

    private static Vector3 GetSpread()
    {
        float angle = Random.value * FullCircleRadians;
        float radius = Random.value * HorizontalSpread;

        return new Vector3(
            Mathf.Cos(angle) * radius,
            Random.Range(MinVerticalSpread, MaxVerticalSpread),
            Mathf.Sin(angle) * radius);
    }
}
