using System;
using UnityEngine;

[Serializable]
public sealed class BossSettings
{
    private const float MinThreshold = 0.05f;
    private const float MaxThreshold = 0.95f;
    private const float ThresholdGap = 0.01f;
    private const float MinInterval = 0.5f;
    private const float MinRadius = 0.5f;
    private const float MinDelay = 0.05f;
    private const float MinAngle = 10f;
    private const float MaxAngle = 180f;
    private const float HalfAngleFactor = 0.5f;
    private const float MinDuration = 0.02f;
    private const float MinHitRadius = 0.1f;
    private const float MinHealthScale = 0.1f;

    [Header("Фазы")]
    [SerializeField, Range(MinThreshold, MaxThreshold)] private float _phase2Threshold = 0.66f;
    [SerializeField, Range(MinThreshold, MaxThreshold)] private float _phase3Threshold = 0.33f;
    [SerializeField, Range(MinThreshold, MaxThreshold)] private float _summonThreshold = 0.5f;

    [Header("Тайминги")]
    [SerializeField] private float _initialCooldown = 2.5f;
    [SerializeField] private float _phase1Interval = 4.5f;
    [SerializeField] private float _phase2Interval = 3.6f;
    [SerializeField] private float _phase3Interval = 2.8f;
    [SerializeField] private float _recoverDuration = 0.8f;
    [SerializeField] private float _summonCastTime = 0.6f;

    [Header("Круг по площади")]
    [SerializeField] private float _circleRadius = 3.2f;
    [SerializeField] private float _circleDelay = 1.1f;
    [SerializeField] private float _circleDamageMultiplier = 1f;

    [Header("Сектор")]
    [SerializeField] private float _sectorRadius = 6.5f;
    [SerializeField, Range(MinAngle, MaxAngle)] private float _sectorAngle = 90f;
    [SerializeField] private float _sectorDelay = 1f;
    [SerializeField] private float _sectorDamageMultiplier = 1.15f;

    [Header("Рывок")]
    [SerializeField] private float _dashDistance = 8f;
    [SerializeField] private float _dashWindup = 0.55f;
    [SerializeField] private float _dashDuration = 0.22f;
    [SerializeField] private float _dashHitRadius = 1.5f;
    [SerializeField] private float _dashDamageMultiplier = 1.25f;
    [SerializeField] private float _dashArenaInset = 2f;

    [Header("Адды")]
    [SerializeField] private EnemyArchetype[] _summonArchetypes =
    {
        EnemyArchetype.Grunt,
        EnemyArchetype.Runner,
        EnemyArchetype.Grunt
    };
    [SerializeField] private float _summonRadius = 4f;
    [SerializeField] private float _summonArenaInset = 2f;
    [SerializeField] private float _summonHealthScale = 1f;

    public float Phase2Threshold => Mathf.Clamp(_phase2Threshold, MinThreshold, MaxThreshold);

    public float Phase3Threshold => Mathf.Clamp(_phase3Threshold, MinThreshold, Phase2Threshold - ThresholdGap);

    public float SummonThreshold => Mathf.Clamp(_summonThreshold, MinThreshold, MaxThreshold);

    public float InitialCooldown => Mathf.Max(0f, _initialCooldown);

    public float Phase1Interval => Mathf.Max(MinInterval, _phase1Interval);

    public float Phase2Interval => Mathf.Max(MinInterval, _phase2Interval);

    public float Phase3Interval => Mathf.Max(MinInterval, _phase3Interval);

    public float RecoverDuration => Mathf.Max(0f, _recoverDuration);

    public float SummonCastTime => Mathf.Max(0f, _summonCastTime);

    public float CircleRadius => Mathf.Max(MinRadius, _circleRadius);

    public float CircleDelay => Mathf.Max(MinDelay, _circleDelay);

    public float CircleDamageMultiplier => Mathf.Max(0f, _circleDamageMultiplier);

    public float SectorRadius => Mathf.Max(MinRadius, _sectorRadius);

    public float SectorHalfAngle => Mathf.Clamp(_sectorAngle, MinAngle, MaxAngle) * HalfAngleFactor;

    public float SectorDelay => Mathf.Max(MinDelay, _sectorDelay);

    public float SectorDamageMultiplier => Mathf.Max(0f, _sectorDamageMultiplier);

    public float DashDistance => Mathf.Max(MinRadius, _dashDistance);

    public float DashWindup => Mathf.Max(MinDelay, _dashWindup);

    public float DashDuration => Mathf.Max(MinDuration, _dashDuration);

    public float DashHitRadius => Mathf.Max(MinHitRadius, _dashHitRadius);

    public float DashDamageMultiplier => Mathf.Max(0f, _dashDamageMultiplier);

    public float DashArenaInset => Mathf.Max(0f, _dashArenaInset);

    public EnemyArchetype[] SummonArchetypes => _summonArchetypes;

    public float SummonRadius => Mathf.Max(MinRadius, _summonRadius);

    public float SummonArenaInset => Mathf.Max(0f, _summonArenaInset);

    public float SummonHealthScale => Mathf.Max(MinHealthScale, _summonHealthScale);
}
