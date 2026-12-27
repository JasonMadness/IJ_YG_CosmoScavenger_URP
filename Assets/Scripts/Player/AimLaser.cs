using UnityEngine;
using UnityEngine.Rendering;

public sealed class AimLaser
{
    private const int PositionCount = 2;
    private const float MinDirectionSqrMagnitude = 0.0001f;
    private const float MinAlpha = 0f;
    private const float MaxAlpha = 1f;
    private const float MinFadeDuration = 0.0001f;
    private const float CurveTimeStart = 0f;
    private const float CurveTimeEnd = 1f;
    private const float CurveValue = 1f;

    private readonly LineRenderer _lineRenderer;
    private readonly Color _color;
    private readonly float _fadeDuration;
    private readonly float _groundOffset;

    private float _alpha;
    private bool _visible;

    public AimLaser(
        Transform parent,
        string objectName,
        Color color,
        float width,
        float fadeDuration,
        float groundOffset)
    {
        _color = color;
        _fadeDuration = Mathf.Max(MinFadeDuration, fadeDuration);
        _groundOffset = groundOffset;

        GameObject laserObject = new GameObject(objectName);
        laserObject.transform.SetParent(parent, false);

        _lineRenderer = laserObject.AddComponent<LineRenderer>();
        _lineRenderer.sharedMaterial = VfxAssets.AdditiveBeam;
        _lineRenderer.useWorldSpace = true;
        _lineRenderer.positionCount = PositionCount;
        _lineRenderer.alignment = LineAlignment.View;
        _lineRenderer.textureMode = LineTextureMode.Stretch;
        _lineRenderer.widthMultiplier = Mathf.Max(0.01f, width);
        _lineRenderer.widthCurve = AnimationCurve.Constant(CurveTimeStart, CurveTimeEnd, CurveValue);
        _lineRenderer.numCapVertices = 0;
        _lineRenderer.numCornerVertices = 0;
        _lineRenderer.generateLightingData = false;
        _lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
        _lineRenderer.receiveShadows = false;
        _lineRenderer.enabled = false;
    }

    public void SetVisible(bool visible)
    {
        _visible = visible;
    }

    public void HideImmediate()
    {
        _visible = false;
        _alpha = MinAlpha;
        _lineRenderer.enabled = false;
    }

    public void Update(Vector3 origin, Vector3 direction, float length, float deltaTime)
    {
        float targetAlpha = _visible ? MaxAlpha : MinAlpha;
        _alpha = Mathf.MoveTowards(_alpha, targetAlpha, deltaTime / _fadeDuration);
        _lineRenderer.enabled = _alpha > MinAlpha;

        if (_alpha <= MinAlpha)
            return;

        if (direction.sqrMagnitude < MinDirectionSqrMagnitude)
            direction = Vector3.forward;

        Vector3 start = new Vector3(origin.x, origin.y + _groundOffset, origin.z);
        Vector3 end = start + direction.normalized * Mathf.Max(0f, length);

        _lineRenderer.SetPosition(0, start);
        _lineRenderer.SetPosition(1, end);
        ApplyAlpha();
    }

    private void ApplyAlpha()
    {
        Color color = _color;
        color.a *= _alpha;
        _lineRenderer.startColor = color;
        _lineRenderer.endColor = color;
    }
}
