using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Телеграф атаки по площади на земле: круг или сектор.
/// Показывает точную зону поражения, по истечении задержки наносит урон один раз.
/// </summary>
public enum TelegraphShape
{
    Circle,
    Sector
}

public sealed class GroundTelegraph : MonoBehaviour
{
    private const int CircleSegments = 64;
    private const int MinArcSegments = 12;
    private const int MaxArcSegments = 64;
    private const float LineHeight = 0.06f;
    private const float OuterWidth = 0.16f;
    private const float InnerWidth = 0.12f;
    private const float MinInnerScale = 0.15f;

    private static readonly Color OuterColor = new Color(1f, 0.18f, 0.1f, 0.9f);
    private static readonly Color InnerColor = new Color(1f, 0.78f, 0.25f, 0.85f);

    private TelegraphShape _shape;
    private Vector3 _forward;
    private float _radius;
    private float _halfAngleDegrees;
    private int _arcSegments;
    private float _delay;
    private float _elapsed;
    private float _damage;
    private Health _target;
    private Transform _owner;
    private LineRenderer _outer;
    private LineRenderer _inner;
    private Material _material;
    private bool _resolved;

    public static GroundTelegraph SpawnCircle(
        Vector3 center,
        float radius,
        float delay,
        float damage,
        Health target,
        Transform owner)
    {
        return Spawn(TelegraphShape.Circle, center, Vector3.forward, radius, 180f, delay, damage, target, owner);
    }

    public static GroundTelegraph SpawnSector(
        Vector3 origin,
        Vector3 forward,
        float radius,
        float halfAngleDegrees,
        float delay,
        float damage,
        Health target,
        Transform owner)
    {
        Vector3 flatForward = new Vector3(forward.x, 0f, forward.z);

        if (flatForward.sqrMagnitude < 0.0001f)
            flatForward = Vector3.forward;

        return Spawn(TelegraphShape.Sector, origin, flatForward.normalized, radius, halfAngleDegrees, delay, damage, target, owner);
    }

    private static GroundTelegraph Spawn(
        TelegraphShape shape,
        Vector3 origin,
        Vector3 forward,
        float radius,
        float halfAngleDegrees,
        float delay,
        float damage,
        Health target,
        Transform owner)
    {
        GameObject effectObject = new GameObject("GroundTelegraph");
        effectObject.transform.position = origin;

        GroundTelegraph telegraph = effectObject.AddComponent<GroundTelegraph>();
        telegraph.Initialize(shape, forward, radius, halfAngleDegrees, delay, damage, target, owner);

        return telegraph;
    }

    private void Initialize(
        TelegraphShape shape,
        Vector3 forward,
        float radius,
        float halfAngleDegrees,
        float delay,
        float damage,
        Health target,
        Transform owner)
    {
        _shape = shape;
        _forward = forward;
        _radius = Mathf.Max(0.1f, radius);
        _halfAngleDegrees = Mathf.Clamp(halfAngleDegrees, 1f, 180f);
        _delay = Mathf.Max(0.01f, delay);
        _damage = Mathf.Max(0f, damage);
        _target = target;
        _owner = owner;

        _arcSegments = Mathf.Clamp(
            Mathf.CeilToInt(MaxArcSegments * (2f * _halfAngleDegrees / 360f)),
            MinArcSegments,
            MaxArcSegments);

        _material = CreateMaterial();

        int pointCount = _shape == TelegraphShape.Circle ? CircleSegments : _arcSegments + 1;
        _outer = CreateLine("Outer", pointCount, OuterWidth);
        _inner = CreateLine("Inner", pointCount, InnerWidth);

        UpdateVisuals(0f);
    }

    private void Update()
    {
        if (_owner == null || !_owner.gameObject.activeInHierarchy)
        {
            Destroy(gameObject);
            return;
        }

        _elapsed += Time.deltaTime;

        float progress = Mathf.Clamp01(_elapsed / _delay);
        UpdateVisuals(progress);

        if (_elapsed < _delay)
            return;

        if (!_resolved)
        {
            _resolved = true;
            DealDamage();
        }

        Destroy(gameObject);
    }

    private void DealDamage()
    {
        if (_target == null || _damage <= 0f || _target.CurrentHealth <= 0f)
            return;

        Vector3 targetPosition = _target.transform.position;
        Vector3 flatTarget = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
        Vector3 toTarget = flatTarget - transform.position;

        if (toTarget.sqrMagnitude > _radius * _radius)
            return;

        if (_shape == TelegraphShape.Sector
            && toTarget.sqrMagnitude > 0.0001f
            && Vector3.Angle(_forward, toTarget) > _halfAngleDegrees)
            return;

        _target.TakeDamage(_damage);
    }

    private void UpdateVisuals(float progress)
    {
        float innerRadius = _radius * Mathf.Lerp(MinInnerScale, 1f, progress);

        UpdateLine(_outer, _radius, OuterColor, Mathf.Lerp(0.9f, 0.45f, progress));
        UpdateLine(_inner, innerRadius, InnerColor, Mathf.Lerp(0.35f, 0.95f, progress));
    }

    private void UpdateLine(LineRenderer line, float radius, Color color, float alpha)
    {
        if (line == null)
            return;

        line.startColor = new Color(color.r, color.g, color.b, alpha);
        line.endColor = new Color(color.r, color.g, color.b, alpha);

        if (_shape == TelegraphShape.Circle)
        {
            for (int i = 0; i < CircleSegments; i++)
            {
                float angle = (i / (float)CircleSegments) * Mathf.PI * 2f;
                line.SetPosition(i, new Vector3(
                    Mathf.Cos(angle) * radius,
                    LineHeight,
                    Mathf.Sin(angle) * radius));
            }

            return;
        }

        Vector3 right = Vector3.Cross(Vector3.up, _forward).normalized;
        line.SetPosition(0, new Vector3(0f, LineHeight, 0f));

        for (int i = 0; i < _arcSegments; i++)
        {
            float t = _arcSegments <= 1 ? 0.5f : i / (float)(_arcSegments - 1);
            float angle = Mathf.Lerp(-_halfAngleDegrees, _halfAngleDegrees, t) * Mathf.Deg2Rad;
            Vector3 direction = _forward * Mathf.Cos(angle) + right * Mathf.Sin(angle);
            line.SetPosition(i + 1, direction * radius + Vector3.up * LineHeight);
        }
    }

    private Material CreateMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            return null;

        return new Material(shader);
    }

    private LineRenderer CreateLine(string objectName, int pointCount, float width)
    {
        GameObject child = new GameObject(objectName);
        child.transform.SetParent(transform, false);

        LineRenderer line = child.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = pointCount;
        line.widthMultiplier = width;
        line.shadowCastingMode = ShadowCastingMode.Off;
        line.receiveShadows = false;

        if (_material != null)
            line.material = _material;

        return line;
    }

    private void OnDestroy()
    {
        if (_material != null)
            Destroy(_material);
    }
}
