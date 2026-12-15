using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Взрыв элитного врага: расширяющееся кольцо-телеграф и урон по площади через задержку.
/// </summary>
public sealed class EliteExplosion : MonoBehaviour
{
    private const int Segments = 48;
    private const float RingHeight = 0.06f;
    private const float RingWidth = 0.12f;

    private float _radius;
    private float _damage;
    private float _delay;
    private float _elapsed;
    private Health _target;
    private LineRenderer _ring;
    private Material _ringMaterial;
    private bool _damaged;

    public static void Spawn(Vector3 position, float radius, float damage, float delay, Health target)
    {
        GameObject effectObject = new GameObject("EliteExplosion");
        effectObject.transform.position = position;

        EliteExplosion explosion = effectObject.AddComponent<EliteExplosion>();
        explosion.Initialize(radius, damage, delay, target);
    }

    private void Initialize(float radius, float damage, float delay, Health target)
    {
        _radius = radius;
        _damage = damage;
        _delay = Mathf.Max(0.01f, delay);
        _target = target;

        _ring = gameObject.AddComponent<LineRenderer>();
        _ring.useWorldSpace = false;
        _ring.loop = true;
        _ring.positionCount = Segments;
        _ring.widthMultiplier = RingWidth;
        _ring.shadowCastingMode = ShadowCastingMode.Off;
        _ring.receiveShadows = false;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader != null)
        {
            _ringMaterial = new Material(shader);
            _ring.material = _ringMaterial;
            ApplyColor(new Color(1f, 0.4f, 0.1f, 0.85f));
        }

        UpdateRing(0f);
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;

        float progress = Mathf.Clamp01(_elapsed / _delay);
        UpdateRing(progress);

        Color color = new Color(1f, 0.4f, 0.1f, Mathf.Lerp(0.85f, 0.15f, progress));
        ApplyColor(color);

        if (_elapsed < _delay)
            return;

        if (!_damaged)
        {
            _damaged = true;
            DealDamage();
        }

        Destroy(gameObject);
    }

    private void ApplyColor(Color color)
    {
        if (_ring == null)
            return;

        _ring.startColor = color;
        _ring.endColor = color;
    }

    private void UpdateRing(float progress)
    {
        if (_ring == null)
            return;

        float currentRadius = Mathf.Lerp(_radius * 0.35f, _radius, progress);

        for (int i = 0; i < Segments; i++)
        {
            float angle = (i / (float)Segments) * Mathf.PI * 2f;
            Vector3 point = new Vector3(
                Mathf.Cos(angle) * currentRadius,
                RingHeight,
                Mathf.Sin(angle) * currentRadius);

            _ring.SetPosition(i, point);
        }
    }

    private void DealDamage()
    {
        if (_target == null || _target.CurrentHealth <= 0f)
            return;

        Vector3 toTarget = _target.transform.position - transform.position;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude > _radius * _radius)
            return;

        _target.TakeDamage(_damage);
    }

    private void OnDestroy()
    {
        if (_ringMaterial != null)
            Destroy(_ringMaterial);
    }
}
