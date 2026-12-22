using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public sealed class VfxManager : MonoBehaviour
{
    private const int MaxActiveSprites = 96;
    private const int MaxSparks = 1200;
    private const int MaxGlows = 1200;
    private const int MaxSmoke = 400;
    private const float ParticleLoopDuration = 5f;
    private const float ParticleStartLifetime = 1f;
    private const float ParticleStartSize = 1f;
    private const float StretchLengthScale = 2.4f;
    private const float StretchVelocityScale = 0.18f;
    private const float SparkGravity = 0.75f;
    private const float GlowGravity = 0.1f;
    private const float SmokeGravity = -0.12f;
    private const float SparkSizeEnd = 0.1f;
    private const float GlowSizeEnd = 0.25f;
    private const float SmokeSizeStart = 0.6f;
    private const float SmokeSizeEnd = 1.35f;
    private const float SparkSortingFudge = -2f;
    private const float GlowSortingFudge = -1f;
    private const float SmokeSortingFudge = 0f;
    private const float SmokeRotationMax = Mathf.PI * 2f;
    private const float SmokeAngularVelocityMin = -1.2f;
    private const float SmokeAngularVelocityMax = 1.2f;
    private const float CurveTimeStart = 0f;
    private const float CurveTimeEnd = 1f;

    private readonly List<VfxEffect> _active = new();
    private readonly Stack<VfxEffect> _pool = new();

    private ParticleSystem _sparks;
    private ParticleSystem _glows;
    private ParticleSystem _smoke;

    private void Awake()
    {
        VfxAssets.Prewarm();
        _sparks = CreateParticleSystem("Sparks", VfxAssets.AdditiveSoftDot, true, SparkGravity, SmokeSizeStart, SparkSizeEnd, SparkSortingFudge, MaxSparks);
        _glows = CreateParticleSystem("Glows", VfxAssets.AdditiveSoftDot, false, GlowGravity, ParticleStartSize, GlowSizeEnd, GlowSortingFudge, MaxGlows);
        _smoke = CreateParticleSystem("Smoke", VfxAssets.AlphaPuff, false, SmokeGravity, SmokeSizeStart, SmokeSizeEnd, SmokeSortingFudge, MaxSmoke);
        SceneManager.sceneUnloaded += HandleSceneUnloaded;
    }

    private void Update()
    {
        for (int i = _active.Count - 1; i >= 0; i--)
        {
            VfxEffect effect = _active[i];

            if (effect.Advance(Time.deltaTime))
                continue;

            _active.RemoveAt(i);
            effect.gameObject.SetActive(false);
            _pool.Push(effect);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneUnloaded -= HandleSceneUnloaded;
    }

    public void PlaySprite(VfxSpriteConfig config)
    {
        VfxEffect effect;

        if (_active.Count >= MaxActiveSprites)
        {
            effect = _active[0];
            _active.RemoveAt(0);
            effect.Stop();
        }
        else if (_pool.Count > 0)
        {
            effect = _pool.Pop();
        }
        else
        {
            effect = CreateEffect();
        }

        effect.Play(config);
        _active.Add(effect);
    }

    public void EmitSpark(Vector3 position, Vector3 velocity, Color color, float size, float lifetime)
    {
        ParticleSystem.EmitParams emitParams = CreateEmitParams(position, velocity, color, size, lifetime);
        _sparks.Emit(emitParams, 1);
    }

    public void EmitGlow(Vector3 position, Vector3 velocity, Color color, float size, float lifetime)
    {
        ParticleSystem.EmitParams emitParams = CreateEmitParams(position, velocity, color, size, lifetime);
        _glows.Emit(emitParams, 1);
    }

    public void EmitSmoke(Vector3 position, Vector3 velocity, Color color, float size, float lifetime)
    {
        ParticleSystem.EmitParams emitParams = CreateEmitParams(position, velocity, color, size, lifetime);
        emitParams.rotation = Random.Range(0f, SmokeRotationMax);
        emitParams.angularVelocity = Random.Range(SmokeAngularVelocityMin, SmokeAngularVelocityMax);
        _smoke.Emit(emitParams, 1);
    }

    public void ClearAll()
    {
        for (int i = 0; i < _active.Count; i++)
        {
            VfxEffect effect = _active[i];
            effect.Stop();
            effect.gameObject.SetActive(false);
            _pool.Push(effect);
        }

        _active.Clear();

        if (_sparks != null)
            _sparks.Clear(true);

        if (_glows != null)
            _glows.Clear(true);

        if (_smoke != null)
            _smoke.Clear(true);
    }

    private void HandleSceneUnloaded(Scene scene)
    {
        ClearAll();
    }

    private VfxEffect CreateEffect()
    {
        GameObject effectObject = new GameObject("VfxEffect");
        effectObject.transform.SetParent(transform, false);
        VfxEffect effect = effectObject.AddComponent<VfxEffect>();
        effect.Initialize();
        effectObject.SetActive(false);
        return effect;
    }

    private ParticleSystem CreateParticleSystem(
        string objectName,
        Material material,
        bool stretched,
        float gravityModifier,
        float sizeStart,
        float sizeEnd,
        float sortingFudge,
        int maxParticles)
    {
        GameObject particleObject = new GameObject(objectName);
        particleObject.transform.SetParent(transform, false);

        ParticleSystem particleSystem = particleObject.AddComponent<ParticleSystem>();
        particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = particleSystem.main;
        main.loop = true;
        main.playOnAwake = true;
        main.duration = ParticleLoopDuration;
        main.startSpeed = 0f;
        main.startLifetime = ParticleStartLifetime;
        main.startSize = ParticleStartSize;
        main.startColor = Color.white;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.gravityModifier = gravityModifier;
        main.maxParticles = maxParticles;
        main.stopAction = ParticleSystemStopAction.None;

        ParticleSystem.EmissionModule emission = particleSystem.emission;
        emission.enabled = false;

        ParticleSystem.ShapeModule shape = particleSystem.shape;
        shape.enabled = false;

        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(CreateFadeGradient());

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = particleSystem.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = AnimationCurve.Linear(CurveTimeStart, sizeStart, CurveTimeEnd, sizeEnd);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(ParticleStartSize, sizeCurve);

        ParticleSystemRenderer renderer = particleObject.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = material;
        renderer.renderMode = stretched ? ParticleSystemRenderMode.Stretch : ParticleSystemRenderMode.Billboard;
        renderer.alignment = ParticleSystemRenderSpace.View;
        renderer.lengthScale = StretchLengthScale;
        renderer.velocityScale = StretchVelocityScale;
        renderer.cameraVelocityScale = 0f;
        renderer.sortingFudge = sortingFudge;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        particleSystem.Play(true);
        return particleSystem;
    }

    private static Gradient CreateFadeGradient()
    {
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        return gradient;
    }

    private static ParticleSystem.EmitParams CreateEmitParams(
        Vector3 position,
        Vector3 velocity,
        Color color,
        float size,
        float lifetime)
    {
        ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();
        emitParams.position = position;
        emitParams.velocity = velocity;
        emitParams.startColor = color;
        emitParams.startSize = size;
        emitParams.startLifetime = lifetime;
        return emitParams;
    }
}
