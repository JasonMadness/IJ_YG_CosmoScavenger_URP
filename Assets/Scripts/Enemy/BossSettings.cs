using System;
using UnityEngine;

/// <summary>
/// Настраиваемые параметры боя с боссом: фазы, тайминги приёмов, урон и вызов аддов.
/// </summary>
[Serializable]
public sealed class BossSettings
{
    [Header("Фазы")]
    [SerializeField, Range(0.05f, 0.95f)] private float _phase2Threshold = 0.66f;
    [SerializeField, Range(0.05f, 0.95f)] private float _phase3Threshold = 0.33f;
    [SerializeField, Range(0.05f, 0.95f)] private float _summonThreshold = 0.5f;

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
    [SerializeField, Range(10f, 180f)] private float _sectorAngle = 90f;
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

    public float Phase2Threshold => Mathf.Clamp(_phase2Threshold, 0.05f, 0.95f);

    public float Phase3Threshold => Mathf.Clamp(_phase3Threshold, 0.05f, Phase2Threshold - 0.01f);

    public float SummonThreshold => Mathf.Clamp(_summonThreshold, 0.05f, 0.95f);

    public float InitialCooldown => Mathf.Max(0f, _initialCooldown);

    public float Phase1Interval => Mathf.Max(0.5f, _phase1Interval);

    public float Phase2Interval => Mathf.Max(0.5f, _phase2Interval);

    public float Phase3Interval => Mathf.Max(0.5f, _phase3Interval);

    public float RecoverDuration => Mathf.Max(0f, _recoverDuration);

    public float SummonCastTime => Mathf.Max(0f, _summonCastTime);

    public float CircleRadius => Mathf.Max(0.5f, _circleRadius);

    public float CircleDelay => Mathf.Max(0.05f, _circleDelay);

    public float CircleDamageMultiplier => Mathf.Max(0f, _circleDamageMultiplier);

    public float SectorRadius => Mathf.Max(0.5f, _sectorRadius);

    public float SectorHalfAngle => Mathf.Clamp(_sectorAngle, 10f, 180f) * 0.5f;

    public float SectorDelay => Mathf.Max(0.05f, _sectorDelay);

    public float SectorDamageMultiplier => Mathf.Max(0f, _sectorDamageMultiplier);

    public float DashDistance => Mathf.Max(0.5f, _dashDistance);

    public float DashWindup => Mathf.Max(0.05f, _dashWindup);

    public float DashDuration => Mathf.Max(0.02f, _dashDuration);

    public float DashHitRadius => Mathf.Max(0.1f, _dashHitRadius);

    public float DashDamageMultiplier => Mathf.Max(0f, _dashDamageMultiplier);

    public float DashArenaInset => Mathf.Max(0f, _dashArenaInset);

    public EnemyArchetype[] SummonArchetypes => _summonArchetypes;

    public float SummonRadius => Mathf.Max(0.5f, _summonRadius);

    public float SummonArenaInset => Mathf.Max(0f, _summonArenaInset);

    public float SummonHealthScale => Mathf.Max(0.1f, _summonHealthScale);
}
