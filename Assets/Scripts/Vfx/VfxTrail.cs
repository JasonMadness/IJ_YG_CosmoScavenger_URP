using UnityEngine;
using UnityEngine.Rendering;

public static class VfxTrail
{
    private const float MinVertexDistance = 0.06f;
    private const float DefaultLifetime = 0.12f;
    private const float DefaultWidth = 0.14f;
    private const float CurveTimeStart = 0f;
    private const float CurveTimeEnd = 1f;
    private const float CurveValue = 1f;

    public static TrailRenderer Ensure(GameObject owner)
    {
        TrailRenderer trail = owner.GetComponent<TrailRenderer>();

        if (trail == null)
        {
            trail = owner.AddComponent<TrailRenderer>();
            Configure(trail);
        }

        return trail;
    }

    public static void Apply(TrailRenderer trail, Color color, float width, float lifetime)
    {
        if (trail == null)
            return;

        trail.sharedMaterial = VfxAssets.AdditiveBeam;
        trail.time = lifetime;
        trail.widthMultiplier = width;
        trail.startColor = color;
        trail.endColor = new Color(color.r, color.g, color.b, 0f);
        trail.Clear();
        trail.emitting = true;
    }

    public static void Stop(TrailRenderer trail)
    {
        if (trail == null)
            return;

        trail.emitting = false;
        trail.Clear();
    }

    private static void Configure(TrailRenderer trail)
    {
        trail.sharedMaterial = VfxAssets.AdditiveBeam;
        trail.alignment = LineAlignment.View;
        trail.textureMode = LineTextureMode.Stretch;
        trail.minVertexDistance = MinVertexDistance;
        trail.time = DefaultLifetime;
        trail.widthMultiplier = DefaultWidth;
        trail.widthCurve = AnimationCurve.Constant(CurveTimeStart, CurveTimeEnd, CurveValue);
        trail.numCapVertices = 0;
        trail.numCornerVertices = 0;
        trail.autodestruct = false;
        trail.generateLightingData = false;
        trail.shadowCastingMode = ShadowCastingMode.Off;
        trail.receiveShadows = false;
        trail.emitting = false;
    }
}
