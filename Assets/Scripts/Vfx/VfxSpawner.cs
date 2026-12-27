using UnityEngine;

public static class VfxSpawner
{
    private const float MinSqrMagnitude = 0.0001f;
    private const float MinRadius = 0.05f;
    private const float MinDuration = 0.01f;
    private const float MinIntensity = 0.1f;
    private const float GroundOffset = 0.08f;
    private const float RingTextureRadius = 0.72f;
    private const float TextureDiameterFactor = 2f;
    private const float RingDiameterFactor = TextureDiameterFactor / RingTextureRadius;
    private const float DiscDiameterFactor = TextureDiameterFactor;
    private const float FullCircleDegrees = 360f;
    private const float FullCircleRadians = Mathf.PI * 2f;
    private const float ExplosionCenterHeight = 0.7f;
    private const float SmokeTintMix = 0.25f;
    private const float BrightMixHigh = 0.55f;
    private const float BrightMix = 0.5f;
    private const float BrightMixLow = 0.45f;
    private const float BrightMixDeep = 0.4f;
    private const float BrightMixDim = 0.35f;
    private const float RingBrightMix = 0.7f;
    private const float CriticalSizeScale = 1.35f;
    private const float NormalSizeScale = 1f;

    private const float ExplosionShakeAmplitude = 0.45f;
    private const float ExplosionShakeDistanceFactor = 2.2f;
    private const float ExplosionShakeDuration = 0.34f;
    private const float TelegraphShakeAmplitude = 0.4f;
    private const float TelegraphShakeDistanceFactor = 1.6f;
    private const float TelegraphShakeDuration = 0.3f;
    private const float BossDeathShakeAmplitude = 0.9f;
    private const float BossDeathShakeDistanceFactor = 3f;
    private const float BossDeathShakeDuration = 0.6f;
    private const float PhaseShakeAmplitude = 0.34f;
    private const float PhaseShakeRadius = 5f;
    private const float PhaseShakeDuration = 0.32f;
    private const float DashEndShakeAmplitude = 0.25f;
    private const float DashEndShakeRadius = 2.6f;
    private const float DashEndShakeDuration = 0.2f;
    private const float PlayerHitShakeAmplitude = 0.32f;
    private const float PlayerHitShakeDuration = 0.24f;

    private const int EmberCount = 2;
    private const int MuzzleSparkCount = 4;
    private const int MuzzleGlowCount = 2;
    private const int HitSparkCount = 7;
    private const int CritSparkCount = 12;
    private const int HitGlowCount = 2;
    private const int CritGlowCount = 4;
    private const int DeathSparkCount = 10;
    private const int DeathGlowCount = 8;
    private const int DeathSmokeCount = 4;
    private const int ExplosionSparkCount = 22;
    private const int ExplosionGlowCount = 12;
    private const int ExplosionSmokeCount = 7;
    private const int CircleSparkCount = 18;
    private const int CircleGlowCount = 10;
    private const int CircleSmokeCount = 4;
    private const int SectorSparkCount = 18;
    private const int SectorGlowCount = 10;
    private const int SectorSmokeCount = 3;
    private const int SummonSparkCount = 8;
    private const int SummonGlowCount = 10;
    private const int SummonSmokeCount = 2;
    private const int PhaseSparkCount = 20;
    private const int PhaseGlowCount = 10;
    private const int BossDeathSparkCount = 48;
    private const int BossDeathGlowCount = 28;
    private const int BossDeathSmokeCount = 14;
    private const int DashEndSparkCount = 8;
    private const int DashEndSmokeCount = 3;

    private const float MuzzleForwardOffset = 0.12f;
    private const float MuzzleStarStartSize = 0.55f;
    private const float MuzzleStarEndSize = 1.25f;
    private const float MuzzleStarDuration = 0.07f;
    private const float MuzzleStarAlpha = 1f;
    private const float MuzzleDotStartSize = 0.8f;
    private const float MuzzleDotEndSize = 1.55f;
    private const float MuzzleDotDuration = 0.1f;
    private const float MuzzleDotAlpha = 0.7f;
    private const float MuzzleSparkCone = 0.3f;
    private const float MuzzleSparkSpeedMin = 5f;
    private const float MuzzleSparkSpeedMax = 11f;
    private const float MuzzleSparkLifeMin = 0.08f;
    private const float MuzzleSparkLifeMax = 0.16f;
    private const float MuzzleSparkSizeMin = 0.07f;
    private const float MuzzleSparkSizeMax = 0.12f;
    private const float MuzzleSparkUpward = 0.12f;
    private const float MuzzleGlowSpread = 0.08f;
    private const float MuzzleGlowSpeedMin = 1.5f;
    private const float MuzzleGlowSpeedMax = 3.5f;
    private const float MuzzleGlowLifeMin = 0.1f;
    private const float MuzzleGlowLifeMax = 0.22f;
    private const float MuzzleGlowSizeMin = 0.08f;
    private const float MuzzleGlowSizeMax = 0.16f;
    private const float MuzzleGlowUpward = 0.15f;

    private const float BossDashImpactScale = 1.4f;
    private const float ImpactStarStartSize = 0.45f;
    private const float ImpactStarEndSize = 0.95f;
    private const float ImpactStarDuration = 0.09f;
    private const float ImpactStarAlpha = 1f;
    private const float ImpactDotStartSize = 0.65f;
    private const float ImpactDotEndSize = 1.15f;
    private const float ImpactDotDuration = 0.12f;
    private const float ImpactDotAlpha = 0.8f;
    private const float ImpactRingStartSize = 0.25f;
    private const float ImpactRingEndSize = 1.35f;
    private const float ImpactRingDuration = 0.22f;
    private const float ImpactRingAlpha = 0.95f;
    private const float ImpactSparkCone = 0.45f;
    private const float ImpactCritSparkCone = 0.65f;
    private const float ImpactSparkSpeedMin = 3f;
    private const float ImpactSparkSpeedMax = 8f;
    private const float ImpactCritSparkSpeedMax = 11f;
    private const float ImpactSparkLifeMin = 0.14f;
    private const float ImpactSparkLifeMax = 0.3f;
    private const float ImpactSparkSizeMin = 0.07f;
    private const float ImpactSparkSizeMax = 0.13f;
    private const float ImpactSparkUpward = 0.25f;
    private const float ImpactGlowSpread = 0.12f;
    private const float ImpactGlowSpeedMin = 0.8f;
    private const float ImpactGlowSpeedMax = 2.5f;
    private const float ImpactCritGlowSpeedMax = 3.5f;
    private const float ImpactGlowLifeMin = 0.15f;
    private const float ImpactGlowLifeMax = 0.3f;
    private const float ImpactGlowSizeMin = 0.08f;
    private const float ImpactGlowSizeMax = 0.15f;
    private const float ImpactGlowUpward = 0.15f;

    private const float DeathDiscStartRadius = 0.2f;
    private const float DeathDiscEndRadius = 1.2f;
    private const float DeathDiscDuration = 0.18f;
    private const float DeathDiscAlpha = 0.55f;
    private const float DeathRippleStartRadius = 0.15f;
    private const float DeathRippleEndRadius = 1.15f;
    private const float DeathRippleDuration = 0.3f;
    private const float DeathRippleAlpha = 0.85f;
    private const float DeathStarStartSize = 0.7f;
    private const float DeathStarEndSize = 1.7f;
    private const float DeathStarDuration = 0.12f;
    private const float DeathStarAlpha = 0.95f;
    private const float DeathDotStartSize = 1f;
    private const float DeathDotEndSize = 2f;
    private const float DeathDotDuration = 0.2f;
    private const float DeathDotAlpha = 0.6f;
    private const float DeathSparkCone = 0.9f;
    private const float DeathSparkSpeedMin = 2f;
    private const float DeathSparkSpeedMax = 6.5f;
    private const float DeathSparkLifeMin = 0.25f;
    private const float DeathSparkLifeMax = 0.5f;
    private const float DeathSparkSizeMin = 0.08f;
    private const float DeathSparkSizeMax = 0.15f;
    private const float DeathSparkUpward = 0.6f;
    private const float DeathGlowSpread = 0.45f;
    private const float DeathGlowSpeedMin = 0.8f;
    private const float DeathGlowSpeedMax = 3.5f;
    private const float DeathGlowLifeMin = 0.3f;
    private const float DeathGlowLifeMax = 0.6f;
    private const float DeathGlowSizeMin = 0.1f;
    private const float DeathGlowSizeMax = 0.22f;
    private const float DeathGlowUpward = 0.5f;
    private const float DeathSmokeSpread = 0.35f;
    private const float DeathSmokeSpeedMin = 0.4f;
    private const float DeathSmokeSpeedMax = 1.2f;
    private const float DeathSmokeLifeMin = 0.5f;
    private const float DeathSmokeLifeMax = 0.9f;
    private const float DeathSmokeSizeMin = 0.55f;
    private const float DeathSmokeSizeMax = 0.9f;

    private const float ExplosionRippleStart = 0.35f;
    private const float ExplosionRippleEnd = 1.08f;
    private const float ExplosionRippleDuration = 0.4f;
    private const float ExplosionRippleAlpha = 0.95f;
    private const float ExplosionOuterStart = 0.2f;
    private const float ExplosionOuterEnd = 1.35f;
    private const float ExplosionOuterDuration = 0.65f;
    private const float ExplosionOuterAlpha = 0.55f;
    private const float ExplosionDiscStart = 0.55f;
    private const float ExplosionDiscEnd = 1.15f;
    private const float ExplosionDiscDuration = 0.22f;
    private const float ExplosionDiscAlpha = 0.65f;
    private const float ExplosionStarStart = 0.6f;
    private const float ExplosionStarEnd = 1.7f;
    private const float ExplosionStarDuration = 0.18f;
    private const float ExplosionStarAlpha = 1f;
    private const float ExplosionDotStart = 0.9f;
    private const float ExplosionDotEnd = 2.3f;
    private const float ExplosionDotDuration = 0.32f;
    private const float ExplosionDotAlpha = 0.65f;
    private const float ExplosionSparkCone = 1.25f;
    private const float ExplosionSparkSpeedMin = 1.1f;
    private const float ExplosionSparkSpeedMax = 2.6f;
    private const float ExplosionSparkLifeMin = 0.3f;
    private const float ExplosionSparkLifeMax = 0.6f;
    private const float ExplosionSparkSizeMin = 0.09f;
    private const float ExplosionSparkSizeMax = 0.18f;
    private const float ExplosionSparkUpward = 0.4f;
    private const float ExplosionGlowSpread = 0.35f;
    private const float ExplosionGlowSpeedMin = 0.4f;
    private const float ExplosionGlowSpeedMax = 1.2f;
    private const float ExplosionGlowLifeMin = 0.35f;
    private const float ExplosionGlowLifeMax = 0.7f;
    private const float ExplosionGlowSizeMin = 0.12f;
    private const float ExplosionGlowSizeMax = 0.28f;
    private const float ExplosionGlowUpward = 0.3f;
    private const float ExplosionSmokeSpread = 0.3f;
    private const float ExplosionSmokeSpeedMin = 0.15f;
    private const float ExplosionSmokeSpeedMax = 0.5f;
    private const float ExplosionSmokeLifeMin = 0.7f;
    private const float ExplosionSmokeLifeMax = 1.2f;
    private const float ExplosionSmokeSizeMin = 0.28f;
    private const float ExplosionSmokeSizeMax = 0.48f;

    private const float EmberDistanceFactor = 0.85f;
    private const float EmberHeightOffset = 0.12f;
    private const float EmberUpSpeedMin = 1.2f;
    private const float EmberUpSpeedMax = 2.8f;
    private const float EmberOutSpeedMin = 0.2f;
    private const float EmberOutSpeedMax = 0.8f;
    private const float EmberSizeMin = 0.08f;
    private const float EmberSizeMax = 0.16f;
    private const float EmberLifeMin = 0.2f;
    private const float EmberLifeMax = 0.38f;

    private const float CircleFillAlphaStart = 0.06f;
    private const float CircleFillAlphaEnd = 0.34f;
    private const float CircleFillPulse = 0.18f;
    private const float CircleFillFrequency = 18f;
    private const float SectorFillAlphaStart = 0.06f;
    private const float SectorFillAlphaEnd = 0.32f;
    private const float SectorFillPulse = 0.16f;
    private const float SectorFillFrequency = 16f;

    private const float CircleRippleStart = 0.55f;
    private const float CircleRippleEnd = 1.08f;
    private const float CircleRippleDuration = 0.32f;
    private const float CircleRippleAlpha = 0.95f;
    private const float CircleOuterStart = 0.3f;
    private const float CircleOuterEnd = 1.25f;
    private const float CircleOuterDuration = 0.55f;
    private const float CircleOuterAlpha = 0.55f;
    private const float CircleDiscStart = 0.6f;
    private const float CircleDiscEnd = 1.15f;
    private const float CircleDiscDuration = 0.2f;
    private const float CircleDiscAlpha = 0.6f;
    private const float CircleStarStart = 0.6f;
    private const float CircleStarEnd = 1.6f;
    private const float CircleStarDuration = 0.17f;
    private const float CircleStarAlpha = 1f;
    private const float CircleDotStart = 0.9f;
    private const float CircleDotEnd = 2.1f;
    private const float CircleDotDuration = 0.28f;
    private const float CircleDotAlpha = 0.6f;
    private const float CircleSparkCone = 1.2f;
    private const float CircleSparkSpeedMin = 1.1f;
    private const float CircleSparkSpeedMax = 2.4f;
    private const float CircleSparkLifeMin = 0.3f;
    private const float CircleSparkLifeMax = 0.55f;
    private const float CircleSparkSizeMin = 0.09f;
    private const float CircleSparkSizeMax = 0.17f;
    private const float CircleSparkUpward = 0.4f;
    private const float CircleGlowSpread = 0.35f;
    private const float CircleGlowSpeedMin = 0.4f;
    private const float CircleGlowSpeedMax = 1.1f;
    private const float CircleGlowLifeMin = 0.32f;
    private const float CircleGlowLifeMax = 0.65f;
    private const float CircleGlowSizeMin = 0.12f;
    private const float CircleGlowSizeMax = 0.26f;
    private const float CircleGlowUpward = 0.3f;
    private const float CircleSmokeSpread = 0.3f;
    private const float CircleSmokeSpeedMin = 0.15f;
    private const float CircleSmokeSpeedMax = 0.45f;
    private const float CircleSmokeLifeMin = 0.65f;
    private const float CircleSmokeLifeMax = 1.1f;
    private const float CircleSmokeSizeMin = 0.25f;
    private const float CircleSmokeSizeMax = 0.45f;

    private const float SectorImpactStartRadius = 0.9f;
    private const float SectorImpactEndRadius = 1.05f;
    private const float SectorImpactDuration = 0.26f;
    private const float SectorImpactAlpha = 0.85f;
    private const float SectorStarStart = 0.35f;
    private const float SectorStarEnd = 0.9f;
    private const float SectorStarDuration = 0.14f;
    private const float SectorStarAlpha = 0.9f;
    private const float SectorSparkSpeedMin = 0.9f;
    private const float SectorSparkSpeedMax = 2.2f;
    private const float SectorSparkLifeMin = 0.28f;
    private const float SectorSparkLifeMax = 0.55f;
    private const float SectorSparkSizeMin = 0.08f;
    private const float SectorSparkSizeMax = 0.16f;
    private const float SectorGlowSpeedMin = 0.35f;
    private const float SectorGlowSpeedMax = 0.9f;
    private const float SectorGlowLifeMin = 0.3f;
    private const float SectorGlowLifeMax = 0.6f;
    private const float SectorGlowSizeMin = 0.12f;
    private const float SectorGlowSizeMax = 0.24f;
    private const float SectorSmokeDistanceMin = 0.35f;
    private const float SectorSmokeDistanceMax = 0.9f;
    private const float SectorSmokeHeightMin = 0.2f;
    private const float SectorSmokeHeightMax = 0.5f;
    private const float SectorSmokeSpeedMin = 0.4f;
    private const float SectorSmokeSpeedMax = 1.2f;
    private const float SectorSmokeUpMin = 0.28f;
    private const float SectorSmokeUpMax = 0.7f;
    private const float SectorSmokeSizeMin = 0.2f;
    private const float SectorSmokeSizeMax = 0.36f;
    private const float SectorSmokeLifeMin = 0.6f;
    private const float SectorSmokeLifeMax = 1f;

    private const float SummonDiscAlphaStart = 0.05f;
    private const float SummonDiscAlphaEnd = 0.3f;
    private const float SummonDiscPulse = 0.22f;
    private const float SummonDiscFrequency = 14f;
    private const float SummonRippleStart = 0.96f;
    private const float SummonRippleEnd = 0.9f;
    private const float SummonRippleAlpha = 0.7f;
    private const float SummonRipplePulse = 0.3f;
    private const float SummonRippleFrequency = 10f;
    private const float SummonCenterHeight = 0.7f;
    private const float SummonRippleRadiusStart = 0.25f;
    private const float SummonRippleRadiusEnd = 1.5f;
    private const float SummonRippleDuration = 0.36f;
    private const float SummonRippleStartAlpha = 0.9f;
    private const float SummonDiscStart = 0.3f;
    private const float SummonDiscEnd = 1f;
    private const float SummonDiscDuration = 0.22f;
    private const float SummonDiscStartAlpha = 0.6f;
    private const float SummonStarStart = 0.6f;
    private const float SummonStarEnd = 1.6f;
    private const float SummonStarDuration = 0.18f;
    private const float SummonStarAlpha = 0.95f;
    private const float SummonDotStart = 0.8f;
    private const float SummonDotEnd = 1.8f;
    private const float SummonDotDuration = 0.26f;
    private const float SummonDotAlpha = 0.55f;
    private const float SummonGlowSpread = 0.25f;
    private const float SummonGlowSpeedMin = 2f;
    private const float SummonGlowSpeedMax = 5f;
    private const float SummonGlowLifeMin = 0.25f;
    private const float SummonGlowLifeMax = 0.5f;
    private const float SummonGlowSizeMin = 0.1f;
    private const float SummonGlowSizeMax = 0.2f;
    private const float SummonGlowUpward = 0.7f;
    private const float SummonSparkCone = 0.9f;
    private const float SummonSparkSpeedMin = 2f;
    private const float SummonSparkSpeedMax = 6f;
    private const float SummonSparkLifeMin = 0.2f;
    private const float SummonSparkLifeMax = 0.45f;
    private const float SummonSparkSizeMin = 0.07f;
    private const float SummonSparkSizeMax = 0.13f;
    private const float SummonSparkUpward = 0.55f;
    private const float SummonSmokeOffset = 0.2f;
    private const float SummonSmokeSpread = 0.2f;
    private const float SummonSmokeSpeedMin = 0.2f;
    private const float SummonSmokeSpeedMax = 0.6f;
    private const float SummonSmokeLifeMin = 0.5f;
    private const float SummonSmokeLifeMax = 0.8f;
    private const float SummonSmokeSizeMin = 0.5f;
    private const float SummonSmokeSizeMax = 0.8f;

    private const float PhaseRippleStart = 0.4f;
    private const float PhaseRippleEnd = 3.4f;
    private const float PhaseRippleDuration = 0.45f;
    private const float PhaseRippleAlpha = 0.95f;
    private const float PhaseOuterStart = 0.3f;
    private const float PhaseOuterEnd = 4.8f;
    private const float PhaseOuterDuration = 0.7f;
    private const float PhaseOuterAlpha = 0.55f;
    private const float PhaseDiscStart = 0.6f;
    private const float PhaseDiscEnd = 2.6f;
    private const float PhaseDiscDuration = 0.28f;
    private const float PhaseDiscAlpha = 0.6f;
    private const float PhaseStarStart = 1f;
    private const float PhaseStarEnd = 3f;
    private const float PhaseStarDuration = 0.22f;
    private const float PhaseStarAlpha = 0.95f;
    private const float PhaseDotStart = 1.5f;
    private const float PhaseDotEnd = 4.2f;
    private const float PhaseDotDuration = 0.38f;
    private const float PhaseDotAlpha = 0.65f;
    private const float PhaseSparkCone = 1.2f;
    private const float PhaseSparkSpeedMin = 3f;
    private const float PhaseSparkSpeedMax = 9f;
    private const float PhaseSparkLifeMin = 0.3f;
    private const float PhaseSparkLifeMax = 0.6f;
    private const float PhaseSparkSizeMin = 0.08f;
    private const float PhaseSparkSizeMax = 0.16f;
    private const float PhaseSparkUpward = 0.4f;
    private const float PhaseGlowSpread = 0.5f;
    private const float PhaseGlowSpeedMin = 1.5f;
    private const float PhaseGlowSpeedMax = 4.5f;
    private const float PhaseGlowLifeMin = 0.35f;
    private const float PhaseGlowLifeMax = 0.7f;
    private const float PhaseGlowSizeMin = 0.12f;
    private const float PhaseGlowSizeMax = 0.24f;
    private const float PhaseGlowUpward = 0.35f;

    private const float BossDeathRippleStart = 0.25f;
    private const float BossDeathRippleEnd = 1.1f;
    private const float BossDeathRippleDuration = 0.5f;
    private const float BossDeathRippleAlpha = 1f;
    private const float BossDeathOuterStart = 0.2f;
    private const float BossDeathOuterEnd = 1.5f;
    private const float BossDeathOuterDuration = 0.8f;
    private const float BossDeathOuterAlpha = 0.65f;
    private const float BossDeathHotStart = 0.1f;
    private const float BossDeathHotEnd = 1.8f;
    private const float BossDeathHotDuration = 1.1f;
    private const float BossDeathHotAlpha = 0.35f;
    private const float BossDeathDiscStart = 0.5f;
    private const float BossDeathDiscEnd = 1.2f;
    private const float BossDeathDiscDuration = 0.3f;
    private const float BossDeathDiscAlpha = 0.75f;
    private const float BossDeathStarStart = 0.45f;
    private const float BossDeathStarEnd = 1.3f;
    private const float BossDeathStarDuration = 0.28f;
    private const float BossDeathStarAlpha = 1f;
    private const float BossDeathSecondStarStart = 0.35f;
    private const float BossDeathSecondStarEnd = 1.1f;
    private const float BossDeathSecondStarDuration = 0.36f;
    private const float BossDeathSecondStarAlpha = 0.9f;
    private const float BossDeathDotStart = 0.7f;
    private const float BossDeathDotEnd = 1.8f;
    private const float BossDeathDotDuration = 0.5f;
    private const float BossDeathDotAlpha = 0.65f;
    private const float BossDeathSparkCone = 1.3f;
    private const float BossDeathSparkSpeedMin = 1.1f;
    private const float BossDeathSparkSpeedMax = 3f;
    private const float BossDeathSparkLifeMin = 0.35f;
    private const float BossDeathSparkLifeMax = 0.8f;
    private const float BossDeathSparkSizeMin = 0.1f;
    private const float BossDeathSparkSizeMax = 0.2f;
    private const float BossDeathSparkUpward = 0.4f;
    private const float BossDeathGlowSpread = 0.5f;
    private const float BossDeathGlowSpeedMin = 1f;
    private const float BossDeathGlowSpeedMax = 6f;
    private const float BossDeathGlowLifeMin = 0.4f;
    private const float BossDeathGlowLifeMax = 0.9f;
    private const float BossDeathGlowSizeMin = 0.15f;
    private const float BossDeathGlowSizeMax = 0.35f;
    private const float BossDeathGlowUpward = 0.35f;
    private const float BossDeathSmokeSpread = 0.4f;
    private const float BossDeathSmokeSpeedMin = 0.5f;
    private const float BossDeathSmokeSpeedMax = 2f;
    private const float BossDeathSmokeLifeMin = 0.9f;
    private const float BossDeathSmokeLifeMax = 1.6f;
    private const float BossDeathSmokeSizeMin = 0.25f;
    private const float BossDeathSmokeSizeMax = 0.5f;

    private const float DashChargeRadiusMin = 0.35f;
    private const float DashChargeRadiusMax = 0.65f;
    private const float DashChargeHeightMin = 0.15f;
    private const float DashChargeHeightMax = 0.5f;
    private const float DashChargeInwardSpeed = 2.5f;
    private const float DashChargeUpSpeedMin = 0.8f;
    private const float DashChargeUpSpeedMax = 1.8f;
    private const float DashChargeSizeMin = 0.1f;
    private const float DashChargeSizeMax = 0.18f;
    private const float DashChargeLifeMin = 0.16f;
    private const float DashChargeLifeMax = 0.28f;

    private const float DashSprayJitter = 0.7f;
    private const float DashSpraySpeedMin = 2f;
    private const float DashSpraySpeedMax = 4.5f;
    private const float DashSprayUpMin = 0.3f;
    private const float DashSprayUpMax = 0.9f;
    private const float DashSprayHeightOffset = 0.15f;
    private const float DashSpraySparkSizeMin = 0.06f;
    private const float DashSpraySparkSizeMax = 0.11f;
    private const float DashSpraySparkLifeMin = 0.15f;
    private const float DashSpraySparkLifeMax = 0.3f;
    private const float DashSprayGlowSpeedMin = 0.5f;
    private const float DashSprayGlowSpeedMax = 1.3f;
    private const float DashSprayGlowJitter = 0.5f;
    private const float DashSprayGlowHeight = 0.12f;
    private const float DashSprayGlowSizeMin = 0.1f;
    private const float DashSprayGlowSizeMax = 0.2f;
    private const float DashSprayGlowLifeMin = 0.2f;
    private const float DashSprayGlowLifeMax = 0.35f;
    private const float DashSpraySmokeHeight = 0.2f;
    private const float DashSpraySmokeSpeedMin = 0.3f;
    private const float DashSpraySmokeSpeedMax = 0.8f;
    private const float DashSpraySmokeSizeMin = 0.4f;
    private const float DashSpraySmokeSizeMax = 0.65f;
    private const float DashSpraySmokeLifeMin = 0.4f;
    private const float DashSpraySmokeLifeMax = 0.7f;

    private const float DashEndRippleStart = 0.2f;
    private const float DashEndRippleEnd = 1.35f;
    private const float DashEndRippleDuration = 0.32f;
    private const float DashEndRippleAlpha = 0.85f;
    private const float DashEndDiscStart = 0.3f;
    private const float DashEndDiscEnd = 0.9f;
    private const float DashEndDiscDuration = 0.18f;
    private const float DashEndDiscAlpha = 0.45f;
    private const float DashEndSparkHeight = 0.2f;
    private const float DashEndSparkCone = 1f;
    private const float DashEndSparkSpeedMin = 1.5f;
    private const float DashEndSparkSpeedMax = 4f;
    private const float DashEndSparkLifeMin = 0.2f;
    private const float DashEndSparkLifeMax = 0.4f;
    private const float DashEndSparkSizeMin = 0.07f;
    private const float DashEndSparkSizeMax = 0.13f;
    private const float DashEndSparkUpward = 0.35f;
    private const float DashEndSmokeHeight = 0.15f;
    private const float DashEndSmokeSpread = 0.35f;
    private const float DashEndSmokeSpeedMin = 0.3f;
    private const float DashEndSmokeSpeedMax = 1f;
    private const float DashEndSmokeLifeMin = 0.45f;
    private const float DashEndSmokeLifeMax = 0.8f;
    private const float DashEndSmokeSizeMin = 0.5f;
    private const float DashEndSmokeSizeMax = 0.85f;

    private const float SmokeDirectionSide = 1f;
    private const float SmokeDirectionMinY = 0.2f;
    private const float SmokeDirectionMaxY = 1f;
    private const float SectorSparkDistanceMin = 0.25f;
    private const float SectorSparkDistanceMax = 1f;
    private const float SectorSparkHeightMin = 0.2f;
    private const float SectorSparkHeightMax = 0.7f;
    private const float SectorSparkUpMin = 0.3f;
    private const float SectorSparkUpMax = 1f;
    private const float SectorSparkUpFactor = 0.35f;
    private const float SectorSparkJitter = 0.8f;
    private const float SectorGlowDistanceMin = 0.15f;
    private const float SectorGlowDistanceMax = 1f;
    private const float SectorGlowHeightMin = 0.15f;
    private const float SectorGlowHeightMax = 0.6f;
    private const float SectorGlowUpMin = 0.4f;
    private const float SectorGlowUpMax = 1.2f;

    private const int PartDropSparkCount = 16;
    private const int PartCollectedSparkCount = 12;
    private const int PartCollectedGlowCount = 10;
    private const float PartDropRippleStart = 0.2f;
    private const float PartDropRippleEnd = 1.6f;
    private const float PartDropRippleDuration = 0.45f;
    private const float PartDropRippleAlpha = 0.9f;
    private const float PartDropDiscStart = 0.15f;
    private const float PartDropDiscEnd = 0.9f;
    private const float PartDropDiscDuration = 0.35f;
    private const float PartDropDiscAlpha = 0.5f;
    private const float PartDropStarStart = 0.5f;
    private const float PartDropStarEnd = 2.2f;
    private const float PartDropStarDuration = 0.25f;
    private const float PartDropStarAlpha = 1f;
    private const float PartDropDotStart = 0.8f;
    private const float PartDropDotEnd = 2.6f;
    private const float PartDropDotDuration = 0.35f;
    private const float PartDropDotAlpha = 0.8f;
    private const float PartDropSparkCone = 0.8f;
    private const float PartDropSparkSpeedMin = 1.5f;
    private const float PartDropSparkSpeedMax = 5f;
    private const float PartDropSparkLifeMin = 0.25f;
    private const float PartDropSparkLifeMax = 0.5f;
    private const float PartDropSparkSizeMin = 0.06f;
    private const float PartDropSparkSizeMax = 0.12f;
    private const float PartDropSparkUpward = 0.5f;
    private const float PartCollectedStarStart = 0.6f;
    private const float PartCollectedStarEnd = 2.4f;
    private const float PartCollectedStarDuration = 0.24f;
    private const float PartCollectedRingStart = 0.4f;
    private const float PartCollectedRingEnd = 2.8f;
    private const float PartCollectedRingDuration = 0.32f;
    private const float PartCollectedRingAlpha = 0.95f;
    private const float PartCollectedSparkCone = 0.9f;
    private const float PartCollectedSparkSpeedMin = 1.5f;
    private const float PartCollectedSparkSpeedMax = 5.5f;
    private const float PartCollectedSparkLifeMin = 0.2f;
    private const float PartCollectedSparkLifeMax = 0.45f;
    private const float PartCollectedSparkSizeMin = 0.06f;
    private const float PartCollectedSparkSizeMax = 0.12f;
    private const float PartCollectedSparkUpward = 0.5f;
    private const float PartCollectedGlowSpread = 0.25f;
    private const float PartCollectedGlowSpeedMin = 0.8f;
    private const float PartCollectedGlowSpeedMax = 3f;
    private const float PartCollectedGlowLifeMin = 0.25f;
    private const float PartCollectedGlowLifeMax = 0.5f;
    private const float PartCollectedGlowSizeMin = 0.1f;
    private const float PartCollectedGlowSizeMax = 0.22f;
    private const float PartCollectedGlowUpward = 0.3f;

    private const int MedKitDropSparkCount = 12;
    private const int MedKitCollectedSparkCount = 10;
    private const int MedKitCollectedGlowCount = 8;
    private const float MedKitDropRippleStart = 0.2f;
    private const float MedKitDropRippleEnd = 1.4f;
    private const float MedKitDropRippleDuration = 0.4f;
    private const float MedKitDropRippleAlpha = 0.85f;
    private const float MedKitDropDiscStart = 0.15f;
    private const float MedKitDropDiscEnd = 0.85f;
    private const float MedKitDropDiscDuration = 0.32f;
    private const float MedKitDropDiscAlpha = 0.45f;
    private const float MedKitDropStarStart = 0.45f;
    private const float MedKitDropStarEnd = 1.8f;
    private const float MedKitDropStarDuration = 0.22f;
    private const float MedKitDropStarAlpha = 0.95f;
    private const float MedKitDropDotStart = 0.7f;
    private const float MedKitDropDotEnd = 2.1f;
    private const float MedKitDropDotDuration = 0.3f;
    private const float MedKitDropDotAlpha = 0.75f;
    private const float MedKitDropSparkCone = 0.8f;
    private const float MedKitDropSparkSpeedMin = 1.5f;
    private const float MedKitDropSparkSpeedMax = 4.5f;
    private const float MedKitDropSparkLifeMin = 0.22f;
    private const float MedKitDropSparkLifeMax = 0.45f;
    private const float MedKitDropSparkSizeMin = 0.05f;
    private const float MedKitDropSparkSizeMax = 0.1f;
    private const float MedKitDropSparkUpward = 0.5f;
    private const float MedKitCollectedStarStart = 0.55f;
    private const float MedKitCollectedStarEnd = 2.1f;
    private const float MedKitCollectedStarDuration = 0.24f;
    private const float MedKitCollectedRingStart = 0.4f;
    private const float MedKitCollectedRingEnd = 2.4f;
    private const float MedKitCollectedRingDuration = 0.32f;
    private const float MedKitCollectedRingAlpha = 0.9f;
    private const float MedKitCollectedSparkCone = 0.85f;
    private const float MedKitCollectedSparkSpeedMin = 1.4f;
    private const float MedKitCollectedSparkSpeedMax = 4.8f;
    private const float MedKitCollectedSparkLifeMin = 0.2f;
    private const float MedKitCollectedSparkLifeMax = 0.42f;
    private const float MedKitCollectedSparkSizeMin = 0.06f;
    private const float MedKitCollectedSparkSizeMax = 0.11f;
    private const float MedKitCollectedSparkUpward = 0.55f;
    private const float MedKitCollectedGlowSpread = 0.25f;
    private const float MedKitCollectedGlowSpeedMin = 0.7f;
    private const float MedKitCollectedGlowSpeedMax = 2.6f;
    private const float MedKitCollectedGlowLifeMin = 0.22f;
    private const float MedKitCollectedGlowLifeMax = 0.45f;
    private const float MedKitCollectedGlowSizeMin = 0.09f;
    private const float MedKitCollectedGlowSizeMax = 0.18f;
    private const float MedKitCollectedGlowUpward = 0.4f;

    public static readonly Color DefaultPlayerColor = new Color(0.3f, 1f, 0.7f, 1f);
    public static readonly Color EnemyProjectileColor = new Color(1f, 0.32f, 0.14f, 1f);
    public static readonly Color DangerColor = new Color(1f, 0.26f, 0.12f, 1f);
    public static readonly Color ExplosionColor = new Color(1f, 0.48f, 0.14f, 1f);
    public static readonly Color EnemyDeathColor = new Color(1f, 0.42f, 0.22f, 1f);
    public static readonly Color ShieldedDeathColor = new Color(0.3f, 0.78f, 1f, 1f);
    public static readonly Color SummonColor = new Color(0.82f, 0.28f, 1f, 1f);
    public static readonly Color PhaseShiftColor = new Color(1f, 0.16f, 0.1f, 1f);
    public static readonly Color PartColor = new Color(1f, 0.78f, 0.22f, 1f);
    public static readonly Color MedKitColor = new Color(0.4f, 1f, 0.55f, 1f);

    private static readonly Color SmokeColor = new Color(0.26f, 0.24f, 0.23f, 0.55f);
    private static readonly Color HotExplosionColor = new Color(1f, 0.3f, 0.1f, 1f);

    private static VfxManager _manager;

    private static VfxManager Manager
    {
        get
        {
            if (_manager == null)
            {
                GameObject managerObject = new GameObject("[VfxManager]");
                Object.DontDestroyOnLoad(managerObject);
                _manager = managerObject.AddComponent<VfxManager>();
            }

            return _manager;
        }
    }

    public static void PlayerDamaged(float damage)
    {
        DamageFlash.Play(damage);
        CameraShake.Play(PlayerHitShakeAmplitude, PlayerHitShakeDuration);
    }

    public static void MuzzleFlash(Vector3 position, Vector3 direction, Color color, float scale)
    {
        Vector3 forward = NormalizeFlatDirection(direction, Vector3.forward);
        Color bright = Color.Lerp(color, Color.white, BrightMixHigh);
        Vector3 origin = position + forward * MuzzleForwardOffset;

        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            origin,
            bright,
            MuzzleStarStartSize * scale,
            MuzzleStarEndSize * scale,
            MuzzleStarDuration,
            MuzzleStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            origin,
            color,
            MuzzleDotStartSize * scale,
            MuzzleDotEndSize * scale,
            MuzzleDotDuration,
            MuzzleDotAlpha,
            0f);
        EmitSparkBurst(
            origin,
            forward,
            MuzzleSparkCone,
            Mathf.RoundToInt(MuzzleSparkCount * scale),
            MuzzleSparkSpeedMin,
            MuzzleSparkSpeedMax,
            MuzzleSparkLifeMin,
            MuzzleSparkLifeMax,
            MuzzleSparkSizeMin,
            MuzzleSparkSizeMax,
            bright,
            MuzzleSparkUpward);
        EmitGlowBurst(
            origin,
            Mathf.RoundToInt(MuzzleGlowCount * scale),
            MuzzleGlowSpread,
            MuzzleGlowSpeedMin,
            MuzzleGlowSpeedMax,
            MuzzleGlowLifeMin,
            MuzzleGlowLifeMax,
            MuzzleGlowSizeMin,
            MuzzleGlowSizeMax,
            color,
            MuzzleGlowUpward);
    }

    public static void HitSpark(Vector3 position, Vector3 normal, Color color, float scale, bool critical)
    {
        SpawnImpact(position, normal, color, scale, critical);
    }

    public static void EnemyProjectileImpact(Vector3 position, Vector3 normal, Color color, float scale)
    {
        SpawnImpact(position, normal, color, scale, false);
    }

    public static void BossDashImpact(Vector3 position, Color color)
    {
        SpawnImpact(position, Vector3.up, color, BossDashImpactScale, true);
    }

    public static void EnemyDeath(Vector3 center, Vector3 groundPosition, Color color, float scale)
    {
        Vector3 ground = GroundPoint(groundPosition);
        Color bright = Color.Lerp(color, Color.white, BrightMixLow);

        SpawnGroundDisc(
            ground,
            DeathDiscStartRadius * scale,
            DeathDiscEndRadius * scale,
            DeathDiscDuration,
            color,
            DeathDiscAlpha,
            0f,
            0f,
            0f);
        SpawnGroundRipple(
            ground,
            DeathRippleStartRadius * scale,
            DeathRippleEndRadius * scale,
            DeathRippleDuration,
            bright,
            DeathRippleAlpha,
            0f,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            center,
            bright,
            DeathStarStartSize * scale,
            DeathStarEndSize * scale,
            DeathStarDuration,
            DeathStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            center,
            color,
            DeathDotStartSize * scale,
            DeathDotEndSize * scale,
            DeathDotDuration,
            DeathDotAlpha,
            0f);
        EmitSparkBurst(
            center,
            Vector3.up,
            DeathSparkCone,
            Mathf.RoundToInt(DeathSparkCount * scale),
            DeathSparkSpeedMin,
            DeathSparkSpeedMax,
            DeathSparkLifeMin,
            DeathSparkLifeMax,
            DeathSparkSizeMin,
            DeathSparkSizeMax,
            bright,
            DeathSparkUpward);
        EmitGlowBurst(
            center,
            Mathf.RoundToInt(DeathGlowCount * scale),
            DeathGlowSpread * scale,
            DeathGlowSpeedMin,
            DeathGlowSpeedMax,
            DeathGlowLifeMin,
            DeathGlowLifeMax,
            DeathGlowSizeMin,
            DeathGlowSizeMax,
            color,
            DeathGlowUpward);
        EmitSmokeBurst(
            center,
            Mathf.RoundToInt(DeathSmokeCount * scale),
            DeathSmokeSpread * scale,
            DeathSmokeSpeedMin,
            DeathSmokeSpeedMax,
            DeathSmokeLifeMin,
            DeathSmokeLifeMax,
            DeathSmokeSizeMin * scale,
            DeathSmokeSizeMax * scale,
            SmokeTint(color));
    }

    public static void Explosion(Vector3 groundPosition, float radius, Color color, float intensity)
    {
        float safeRadius = Mathf.Max(MinRadius, radius);
        float safeIntensity = Mathf.Max(MinIntensity, intensity);
        Vector3 ground = GroundPoint(groundPosition);
        Vector3 center = ground + Vector3.up * (ExplosionCenterHeight * safeIntensity);
        Color bright = Color.Lerp(color, Color.white, BrightMixHigh);

        SpawnGroundRipple(
            ground,
            safeRadius * ExplosionRippleStart,
            safeRadius * ExplosionRippleEnd,
            ExplosionRippleDuration,
            bright,
            ExplosionRippleAlpha,
            0f,
            0f);
        SpawnGroundRipple(
            ground,
            safeRadius * ExplosionOuterStart,
            safeRadius * ExplosionOuterEnd,
            ExplosionOuterDuration,
            color,
            ExplosionOuterAlpha,
            0f,
            0f);
        SpawnGroundDisc(
            ground,
            safeRadius * ExplosionDiscStart,
            safeRadius * ExplosionDiscEnd,
            ExplosionDiscDuration,
            bright,
            ExplosionDiscAlpha,
            0f,
            0f,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            center,
            bright,
            safeRadius * ExplosionStarStart,
            safeRadius * ExplosionStarEnd,
            ExplosionStarDuration,
            ExplosionStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            center,
            color,
            safeRadius * ExplosionDotStart,
            safeRadius * ExplosionDotEnd,
            ExplosionDotDuration,
            ExplosionDotAlpha,
            0f);
        EmitSparkBurst(
            center,
            Vector3.up,
            ExplosionSparkCone,
            Mathf.RoundToInt(ExplosionSparkCount * safeIntensity),
            safeRadius * ExplosionSparkSpeedMin,
            safeRadius * ExplosionSparkSpeedMax,
            ExplosionSparkLifeMin,
            ExplosionSparkLifeMax,
            ExplosionSparkSizeMin,
            ExplosionSparkSizeMax,
            bright,
            ExplosionSparkUpward);
        EmitGlowBurst(
            center,
            Mathf.RoundToInt(ExplosionGlowCount * safeIntensity),
            safeRadius * ExplosionGlowSpread,
            safeRadius * ExplosionGlowSpeedMin,
            safeRadius * ExplosionGlowSpeedMax,
            ExplosionGlowLifeMin,
            ExplosionGlowLifeMax,
            ExplosionGlowSizeMin,
            ExplosionGlowSizeMax,
            color,
            ExplosionGlowUpward);
        EmitSmokeBurst(
            center,
            Mathf.RoundToInt(ExplosionSmokeCount * safeIntensity),
            safeRadius * ExplosionSmokeSpread,
            safeRadius * ExplosionSmokeSpeedMin,
            safeRadius * ExplosionSmokeSpeedMax,
            ExplosionSmokeLifeMin,
            ExplosionSmokeLifeMax,
            safeRadius * ExplosionSmokeSizeMin,
            safeRadius * ExplosionSmokeSizeMax,
            SmokeTint(color));
        CameraShake.PlayAt(ground, ExplosionShakeAmplitude * safeIntensity, safeRadius * ExplosionShakeDistanceFactor, ExplosionShakeDuration);
    }

    public static void ExplosionEmbers(Vector3 groundPosition, float radius, Color color)
    {
        Vector3 ground = GroundPoint(groundPosition);
        Color bright = Color.Lerp(color, Color.white, BrightMixDeep);

        for (int i = 0; i < EmberCount; i++)
        {
            float angle = Random.value * FullCircleRadians;
            float distance = Random.value * radius * EmberDistanceFactor;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
            Vector3 position = ground + offset + Vector3.up * EmberHeightOffset;
            Vector3 velocity = Vector3.up * Random.Range(EmberUpSpeedMin, EmberUpSpeedMax)
                - offset.normalized * Random.Range(EmberOutSpeedMin, EmberOutSpeedMax);
            Manager.EmitGlow(
                position,
                velocity,
                bright,
                Random.Range(EmberSizeMin, EmberSizeMax),
                Random.Range(EmberLifeMin, EmberLifeMax));
        }
    }

    public static void TelegraphFill(
        Vector3 groundPosition,
        TelegraphShape shape,
        Vector3 forward,
        float radius,
        float halfAngleDegrees,
        float delay,
        Color color)
    {
        float safeRadius = Mathf.Max(MinRadius, radius);
        float safeDelay = Mathf.Max(MinDuration, delay);
        Vector3 ground = GroundPoint(groundPosition);

        if (shape == TelegraphShape.Circle)
        {
            SpawnGroundDisc(
                ground,
                safeRadius,
                safeRadius,
                safeDelay,
                color,
                CircleFillAlphaStart,
                CircleFillAlphaEnd,
                CircleFillPulse,
                CircleFillFrequency);
            return;
        }

        SpawnSectorFill(
            ground,
            forward,
            safeRadius,
            safeRadius,
            halfAngleDegrees,
            safeDelay,
            color,
            SectorFillAlphaStart,
            SectorFillAlphaEnd,
            SectorFillPulse,
            SectorFillFrequency);
    }

    public static void TelegraphImpact(
        Vector3 groundPosition,
        TelegraphShape shape,
        Vector3 forward,
        float radius,
        float halfAngleDegrees,
        Color color)
    {
        float safeRadius = Mathf.Max(MinRadius, radius);
        Vector3 ground = GroundPoint(groundPosition);
        Color bright = Color.Lerp(color, Color.white, BrightMix);
        Vector3 center = ground + Vector3.up * ExplosionCenterHeight;

        if (shape == TelegraphShape.Circle)
        {
            SpawnGroundRipple(
                ground,
                safeRadius * CircleRippleStart,
                safeRadius * CircleRippleEnd,
                CircleRippleDuration,
                bright,
                CircleRippleAlpha,
                0f,
                0f);
            SpawnGroundRipple(
                ground,
                safeRadius * CircleOuterStart,
                safeRadius * CircleOuterEnd,
                CircleOuterDuration,
                color,
                CircleOuterAlpha,
                0f,
                0f);
            SpawnGroundDisc(
                ground,
                safeRadius * CircleDiscStart,
                safeRadius * CircleDiscEnd,
                CircleDiscDuration,
                bright,
                CircleDiscAlpha,
                0f,
                0f,
                0f);
            SpawnBillboardFlash(
                VfxAssets.AdditiveStar,
                center,
                bright,
                safeRadius * CircleStarStart,
                safeRadius * CircleStarEnd,
                CircleStarDuration,
                CircleStarAlpha,
                Random.Range(0f, FullCircleDegrees));
            SpawnBillboardFlash(
                VfxAssets.AdditiveSoftDot,
                center,
                color,
                safeRadius * CircleDotStart,
                safeRadius * CircleDotEnd,
                CircleDotDuration,
                CircleDotAlpha,
                0f);
            EmitSparkBurst(
                center,
                Vector3.up,
                CircleSparkCone,
                CircleSparkCount,
                safeRadius * CircleSparkSpeedMin,
                safeRadius * CircleSparkSpeedMax,
                CircleSparkLifeMin,
                CircleSparkLifeMax,
                CircleSparkSizeMin,
                CircleSparkSizeMax,
                bright,
                CircleSparkUpward);
            EmitGlowBurst(
                center,
                CircleGlowCount,
                safeRadius * CircleGlowSpread,
                safeRadius * CircleGlowSpeedMin,
                safeRadius * CircleGlowSpeedMax,
                CircleGlowLifeMin,
                CircleGlowLifeMax,
                CircleGlowSizeMin,
                CircleGlowSizeMax,
                color,
                CircleGlowUpward);
            EmitSmokeBurst(
                center,
                CircleSmokeCount,
                safeRadius * CircleSmokeSpread,
                safeRadius * CircleSmokeSpeedMin,
                safeRadius * CircleSmokeSpeedMax,
                CircleSmokeLifeMin,
                CircleSmokeLifeMax,
                safeRadius * CircleSmokeSizeMin,
                safeRadius * CircleSmokeSizeMax,
                SmokeTint(color));
            CameraShake.PlayAt(ground, TelegraphShakeAmplitude, safeRadius * TelegraphShakeDistanceFactor, TelegraphShakeDuration);
            return;
        }

        Vector3 flatForward = NormalizeFlatDirection(forward, Vector3.forward);
        SpawnSectorFill(
            ground,
            flatForward,
            safeRadius * SectorImpactStartRadius,
            safeRadius * SectorImpactEndRadius,
            halfAngleDegrees,
            SectorImpactDuration,
            bright,
            SectorImpactAlpha,
            0f,
            0f,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            center,
            bright,
            safeRadius * SectorStarStart,
            safeRadius * SectorStarEnd,
            SectorStarDuration,
            SectorStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        EmitSectorBurst(
            ground,
            flatForward,
            halfAngleDegrees,
            safeRadius,
            SectorSparkCount,
            safeRadius * SectorSparkSpeedMin,
            safeRadius * SectorSparkSpeedMax,
            SectorSparkLifeMin,
            SectorSparkLifeMax,
            SectorSparkSizeMin,
            SectorSparkSizeMax,
            bright);
        EmitSectorGlowBurst(
            ground,
            flatForward,
            halfAngleDegrees,
            safeRadius,
            SectorGlowCount,
            safeRadius * SectorGlowSpeedMin,
            safeRadius * SectorGlowSpeedMax,
            SectorGlowLifeMin,
            SectorGlowLifeMax,
            SectorGlowSizeMin,
            SectorGlowSizeMax,
            color);
        EmitSectorSmokeBurst(
            ground,
            flatForward,
            halfAngleDegrees,
            safeRadius,
            SectorSmokeCount,
            SmokeTint(color));
        CameraShake.PlayAt(ground, TelegraphShakeAmplitude, safeRadius * TelegraphShakeDistanceFactor, TelegraphShakeDuration);
    }

    public static void SummonTelegraph(Vector3 groundPosition, float radius, float delay, Color color)
    {
        float safeRadius = Mathf.Max(MinRadius, radius);
        float safeDelay = Mathf.Max(MinDuration, delay);
        Vector3 ground = GroundPoint(groundPosition);

        SpawnGroundDisc(
            ground,
            safeRadius,
            safeRadius,
            safeDelay,
            color,
            SummonDiscAlphaStart,
            SummonDiscAlphaEnd,
            SummonDiscPulse,
            SummonDiscFrequency);
        SpawnGroundRipple(
            ground,
            safeRadius * SummonRippleStart,
            safeRadius * SummonRippleEnd,
            safeDelay,
            color,
            SummonRippleAlpha,
            SummonRipplePulse,
            SummonRippleFrequency);
    }

    public static void SummonSpawn(Vector3 groundPosition, Color color)
    {
        Vector3 ground = GroundPoint(groundPosition);
        Vector3 center = ground + Vector3.up * SummonCenterHeight;
        Color bright = Color.Lerp(color, Color.white, BrightMix);

        SpawnGroundRipple(
            ground,
            SummonRippleRadiusStart,
            SummonRippleRadiusEnd,
            SummonRippleDuration,
            bright,
            SummonRippleStartAlpha,
            0f,
            0f);
        SpawnGroundDisc(
            ground,
            SummonDiscStart,
            SummonDiscEnd,
            SummonDiscDuration,
            color,
            SummonDiscStartAlpha,
            0f,
            0f,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            center,
            bright,
            SummonStarStart,
            SummonStarEnd,
            SummonStarDuration,
            SummonStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            center,
            color,
            SummonDotStart,
            SummonDotEnd,
            SummonDotDuration,
            SummonDotAlpha,
            0f);
        EmitGlowBurst(
            center,
            SummonGlowCount,
            SummonGlowSpread,
            SummonGlowSpeedMin,
            SummonGlowSpeedMax,
            SummonGlowLifeMin,
            SummonGlowLifeMax,
            SummonGlowSizeMin,
            SummonGlowSizeMax,
            bright,
            SummonGlowUpward);
        EmitSparkBurst(
            center,
            Vector3.up,
            SummonSparkCone,
            SummonSparkCount,
            SummonSparkSpeedMin,
            SummonSparkSpeedMax,
            SummonSparkLifeMin,
            SummonSparkLifeMax,
            SummonSparkSizeMin,
            SummonSparkSizeMax,
            bright,
            SummonSparkUpward);
        EmitSmokeBurst(
            ground + Vector3.up * SummonSmokeOffset,
            SummonSmokeCount,
            SummonSmokeSpread,
            SummonSmokeSpeedMin,
            SummonSmokeSpeedMax,
            SummonSmokeLifeMin,
            SummonSmokeLifeMax,
            SummonSmokeSizeMin,
            SummonSmokeSizeMax,
            SmokeTint(color));
    }

    public static void BossPhaseShift(Vector3 center, Vector3 groundPosition, Color color)
    {
        Vector3 ground = GroundPoint(groundPosition);
        Vector3 flashCenter = ground + Vector3.up * ExplosionCenterHeight;
        Color bright = Color.Lerp(color, Color.white, BrightMix);

        SpawnGroundRipple(
            ground,
            PhaseRippleStart,
            PhaseRippleEnd,
            PhaseRippleDuration,
            bright,
            PhaseRippleAlpha,
            0f,
            0f);
        SpawnGroundRipple(
            ground,
            PhaseOuterStart,
            PhaseOuterEnd,
            PhaseOuterDuration,
            color,
            PhaseOuterAlpha,
            0f,
            0f);
        SpawnGroundDisc(
            ground,
            PhaseDiscStart,
            PhaseDiscEnd,
            PhaseDiscDuration,
            color,
            PhaseDiscAlpha,
            0f,
            0f,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            center,
            bright,
            PhaseStarStart,
            PhaseStarEnd,
            PhaseStarDuration,
            PhaseStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            flashCenter,
            color,
            PhaseDotStart,
            PhaseDotEnd,
            PhaseDotDuration,
            PhaseDotAlpha,
            0f);
        EmitSparkBurst(
            center,
            Vector3.up,
            PhaseSparkCone,
            PhaseSparkCount,
            PhaseSparkSpeedMin,
            PhaseSparkSpeedMax,
            PhaseSparkLifeMin,
            PhaseSparkLifeMax,
            PhaseSparkSizeMin,
            PhaseSparkSizeMax,
            bright,
            PhaseSparkUpward);
        EmitGlowBurst(
            center,
            PhaseGlowCount,
            PhaseGlowSpread,
            PhaseGlowSpeedMin,
            PhaseGlowSpeedMax,
            PhaseGlowLifeMin,
            PhaseGlowLifeMax,
            PhaseGlowSizeMin,
            PhaseGlowSizeMax,
            color,
            PhaseGlowUpward);
        CameraShake.PlayAt(ground, PhaseShakeAmplitude, PhaseShakeRadius, PhaseShakeDuration);
    }

    public static void BossDeath(Vector3 center, Vector3 groundPosition, float radius)
    {
        float safeRadius = Mathf.Max(MinRadius, radius);
        Vector3 ground = GroundPoint(groundPosition);
        Color bright = Color.Lerp(ExplosionColor, Color.white, BrightMixHigh);
        Vector3 flashCenter = ground + Vector3.up * ExplosionCenterHeight;

        SpawnGroundRipple(
            ground,
            safeRadius * BossDeathRippleStart,
            safeRadius * BossDeathRippleEnd,
            BossDeathRippleDuration,
            bright,
            BossDeathRippleAlpha,
            0f,
            0f);
        SpawnGroundRipple(
            ground,
            safeRadius * BossDeathOuterStart,
            safeRadius * BossDeathOuterEnd,
            BossDeathOuterDuration,
            ExplosionColor,
            BossDeathOuterAlpha,
            0f,
            0f);
        SpawnGroundRipple(
            ground,
            safeRadius * BossDeathHotStart,
            safeRadius * BossDeathHotEnd,
            BossDeathHotDuration,
            HotExplosionColor,
            BossDeathHotAlpha,
            0f,
            0f);
        SpawnGroundDisc(
            ground,
            safeRadius * BossDeathDiscStart,
            safeRadius * BossDeathDiscEnd,
            BossDeathDiscDuration,
            bright,
            BossDeathDiscAlpha,
            0f,
            0f,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            center,
            bright,
            safeRadius * BossDeathStarStart,
            safeRadius * BossDeathStarEnd,
            BossDeathStarDuration,
            BossDeathStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            flashCenter,
            bright,
            safeRadius * BossDeathSecondStarStart,
            safeRadius * BossDeathSecondStarEnd,
            BossDeathSecondStarDuration,
            BossDeathSecondStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            flashCenter,
            ExplosionColor,
            safeRadius * BossDeathDotStart,
            safeRadius * BossDeathDotEnd,
            BossDeathDotDuration,
            BossDeathDotAlpha,
            0f);
        EmitSparkBurst(
            center,
            Vector3.up,
            BossDeathSparkCone,
            BossDeathSparkCount,
            safeRadius * BossDeathSparkSpeedMin,
            safeRadius * BossDeathSparkSpeedMax,
            BossDeathSparkLifeMin,
            BossDeathSparkLifeMax,
            BossDeathSparkSizeMin,
            BossDeathSparkSizeMax,
            bright,
            BossDeathSparkUpward);
        EmitGlowBurst(
            center,
            BossDeathGlowCount,
            safeRadius * BossDeathGlowSpread,
            BossDeathGlowSpeedMin,
            BossDeathGlowSpeedMax,
            BossDeathGlowLifeMin,
            BossDeathGlowLifeMax,
            BossDeathGlowSizeMin,
            BossDeathGlowSizeMax,
            ExplosionColor,
            BossDeathGlowUpward);
        EmitSmokeBurst(
            flashCenter,
            BossDeathSmokeCount,
            safeRadius * BossDeathSmokeSpread,
            BossDeathSmokeSpeedMin,
            BossDeathSmokeSpeedMax,
            BossDeathSmokeLifeMin,
            BossDeathSmokeLifeMax,
            safeRadius * BossDeathSmokeSizeMin,
            safeRadius * BossDeathSmokeSizeMax,
            SmokeTint(ExplosionColor));
        CameraShake.PlayAt(
            ground,
            BossDeathShakeAmplitude,
            safeRadius * BossDeathShakeDistanceFactor,
            BossDeathShakeDuration);
    }

    public static void DashCharge(Vector3 footPosition, Color color)
    {
        Color bright = Color.Lerp(color, Color.white, BrightMixLow);

        for (int i = 0; i < EmberCount; i++)
        {
            float angle = Random.value * FullCircleRadians;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle))
                * Random.Range(DashChargeRadiusMin, DashChargeRadiusMax);
            Vector3 position = footPosition
                + offset
                + Vector3.up * Random.Range(DashChargeHeightMin, DashChargeHeightMax);
            Vector3 velocity = -offset * DashChargeInwardSpeed
                + Vector3.up * Random.Range(DashChargeUpSpeedMin, DashChargeUpSpeedMax);
            Manager.EmitGlow(
                position,
                velocity,
                bright,
                Random.Range(DashChargeSizeMin, DashChargeSizeMax),
                Random.Range(DashChargeLifeMin, DashChargeLifeMax));
        }
    }

    public static void DashSpray(Vector3 footPosition, Vector3 direction, Color color)
    {
        Vector3 dir = NormalizeFlatDirection(direction, Vector3.forward);
        Color bright = Color.Lerp(color, Color.white, BrightMixDim);
        Color smoke = SmokeTint(color);

        for (int i = 0; i < EmberCount; i++)
        {
            Vector3 jitter = Random.insideUnitSphere * DashSprayJitter;
            Vector3 velocity = -dir * Random.Range(DashSpraySpeedMin, DashSpraySpeedMax)
                + jitter
                + Vector3.up * Random.Range(DashSprayUpMin, DashSprayUpMax);
            Manager.EmitSpark(
                footPosition + Vector3.up * DashSprayHeightOffset,
                velocity,
                bright,
                Random.Range(DashSpraySparkSizeMin, DashSpraySparkSizeMax),
                Random.Range(DashSpraySparkLifeMin, DashSpraySparkLifeMax));
        }

        Vector3 glowVelocity = Vector3.up * Random.Range(DashSprayGlowSpeedMin, DashSprayGlowSpeedMax)
            + Random.insideUnitSphere * DashSprayGlowJitter;
        Manager.EmitGlow(
            footPosition + Vector3.up * DashSprayGlowHeight,
            glowVelocity,
            color,
            Random.Range(DashSprayGlowSizeMin, DashSprayGlowSizeMax),
            Random.Range(DashSprayGlowLifeMin, DashSprayGlowLifeMax));
        Manager.EmitSmoke(
            footPosition + Vector3.up * DashSpraySmokeHeight,
            Vector3.up * Random.Range(DashSpraySmokeSpeedMin, DashSpraySmokeSpeedMax),
            smoke,
            Random.Range(DashSpraySmokeSizeMin, DashSpraySmokeSizeMax),
            Random.Range(DashSpraySmokeLifeMin, DashSpraySmokeLifeMax));
    }

    public static void DashEnd(Vector3 groundPosition, Color color)
    {
        Vector3 ground = GroundPoint(groundPosition);
        Color bright = Color.Lerp(color, Color.white, BrightMixDeep);

        SpawnGroundRipple(
            ground,
            DashEndRippleStart,
            DashEndRippleEnd,
            DashEndRippleDuration,
            bright,
            DashEndRippleAlpha,
            0f,
            0f);
        SpawnGroundDisc(
            ground,
            DashEndDiscStart,
            DashEndDiscEnd,
            DashEndDiscDuration,
            color,
            DashEndDiscAlpha,
            0f,
            0f,
            0f);
        EmitSparkBurst(
            ground + Vector3.up * DashEndSparkHeight,
            Vector3.up,
            DashEndSparkCone,
            DashEndSparkCount,
            DashEndSparkSpeedMin,
            DashEndSparkSpeedMax,
            DashEndSparkLifeMin,
            DashEndSparkLifeMax,
            DashEndSparkSizeMin,
            DashEndSparkSizeMax,
            bright,
            DashEndSparkUpward);
        EmitSmokeBurst(
            ground + Vector3.up * DashEndSmokeHeight,
            DashEndSmokeCount,
            DashEndSmokeSpread,
            DashEndSmokeSpeedMin,
            DashEndSmokeSpeedMax,
            DashEndSmokeLifeMin,
            DashEndSmokeLifeMax,
            DashEndSmokeSizeMin,
            DashEndSmokeSizeMax,
            SmokeTint(color));
        CameraShake.PlayAt(ground, DashEndShakeAmplitude, DashEndShakeRadius, DashEndShakeDuration);
    }

    public static void PartDrop(Vector3 groundPosition)
    {
        Vector3 ground = GroundPoint(groundPosition);
        Vector3 center = ground + Vector3.up * ExplosionCenterHeight;
        Color bright = Color.Lerp(PartColor, Color.white, BrightMixHigh);

        SpawnGroundRipple(
            ground,
            PartDropRippleStart,
            PartDropRippleEnd,
            PartDropRippleDuration,
            bright,
            PartDropRippleAlpha,
            0f,
            0f);
        SpawnGroundDisc(
            ground,
            PartDropDiscStart,
            PartDropDiscEnd,
            PartDropDiscDuration,
            PartColor,
            PartDropDiscAlpha,
            0f,
            0f,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            center,
            bright,
            PartDropStarStart,
            PartDropStarEnd,
            PartDropStarDuration,
            PartDropStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            center,
            PartColor,
            PartDropDotStart,
            PartDropDotEnd,
            PartDropDotDuration,
            PartDropDotAlpha,
            0f);
        EmitSparkBurst(
            center,
            Vector3.up,
            PartDropSparkCone,
            PartDropSparkCount,
            PartDropSparkSpeedMin,
            PartDropSparkSpeedMax,
            PartDropSparkLifeMin,
            PartDropSparkLifeMax,
            PartDropSparkSizeMin,
            PartDropSparkSizeMax,
            bright,
            PartDropSparkUpward);
    }

    public static void PartCollected(Vector3 position)
    {
        Color bright = Color.Lerp(PartColor, Color.white, BrightMixHigh);

        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            position,
            bright,
            PartCollectedStarStart,
            PartCollectedStarEnd,
            PartCollectedStarDuration,
            PartDropStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveRing,
            position,
            Color.Lerp(PartColor, Color.white, RingBrightMix),
            PartCollectedRingStart,
            PartCollectedRingEnd,
            PartCollectedRingDuration,
            PartCollectedRingAlpha,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            position,
            PartColor,
            PartDropDotStart,
            PartDropDotEnd,
            PartDropDotDuration,
            PartDropDotAlpha,
            0f);
        EmitSparkBurst(
            position,
            Vector3.up,
            PartCollectedSparkCone,
            PartCollectedSparkCount,
            PartCollectedSparkSpeedMin,
            PartCollectedSparkSpeedMax,
            PartCollectedSparkLifeMin,
            PartCollectedSparkLifeMax,
            PartCollectedSparkSizeMin,
            PartCollectedSparkSizeMax,
            bright,
            PartCollectedSparkUpward);
        EmitGlowBurst(
            position,
            PartCollectedGlowCount,
            PartCollectedGlowSpread,
            PartCollectedGlowSpeedMin,
            PartCollectedGlowSpeedMax,
            PartCollectedGlowLifeMin,
            PartCollectedGlowLifeMax,
            PartCollectedGlowSizeMin,
            PartCollectedGlowSizeMax,
            PartColor,
            PartCollectedGlowUpward);
    }

    public static void MedKitDrop(Vector3 groundPosition)
    {
        Vector3 ground = GroundPoint(groundPosition);
        Vector3 center = ground + Vector3.up * ExplosionCenterHeight;
        Color bright = Color.Lerp(MedKitColor, Color.white, BrightMixHigh);

        SpawnGroundRipple(
            ground,
            MedKitDropRippleStart,
            MedKitDropRippleEnd,
            MedKitDropRippleDuration,
            bright,
            MedKitDropRippleAlpha,
            0f,
            0f);
        SpawnGroundDisc(
            ground,
            MedKitDropDiscStart,
            MedKitDropDiscEnd,
            MedKitDropDiscDuration,
            MedKitColor,
            MedKitDropDiscAlpha,
            0f,
            0f,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            center,
            bright,
            MedKitDropStarStart,
            MedKitDropStarEnd,
            MedKitDropStarDuration,
            MedKitDropStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            center,
            MedKitColor,
            MedKitDropDotStart,
            MedKitDropDotEnd,
            MedKitDropDotDuration,
            MedKitDropDotAlpha,
            0f);
        EmitSparkBurst(
            center,
            Vector3.up,
            MedKitDropSparkCone,
            MedKitDropSparkCount,
            MedKitDropSparkSpeedMin,
            MedKitDropSparkSpeedMax,
            MedKitDropSparkLifeMin,
            MedKitDropSparkLifeMax,
            MedKitDropSparkSizeMin,
            MedKitDropSparkSizeMax,
            bright,
            MedKitDropSparkUpward);
    }

    public static void MedKitCollected(Vector3 position)
    {
        Color bright = Color.Lerp(MedKitColor, Color.white, BrightMixHigh);

        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            position,
            bright,
            MedKitCollectedStarStart,
            MedKitCollectedStarEnd,
            MedKitCollectedStarDuration,
            MedKitDropStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveRing,
            position,
            Color.Lerp(MedKitColor, Color.white, RingBrightMix),
            MedKitCollectedRingStart,
            MedKitCollectedRingEnd,
            MedKitCollectedRingDuration,
            MedKitCollectedRingAlpha,
            0f);
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            position,
            MedKitColor,
            MedKitDropDotStart,
            MedKitDropDotEnd,
            MedKitDropDotDuration,
            MedKitDropDotAlpha,
            0f);
        EmitSparkBurst(
            position,
            Vector3.up,
            MedKitCollectedSparkCone,
            MedKitCollectedSparkCount,
            MedKitCollectedSparkSpeedMin,
            MedKitCollectedSparkSpeedMax,
            MedKitCollectedSparkLifeMin,
            MedKitCollectedSparkLifeMax,
            MedKitCollectedSparkSizeMin,
            MedKitCollectedSparkSizeMax,
            bright,
            MedKitCollectedSparkUpward);
        EmitGlowBurst(
            position,
            MedKitCollectedGlowCount,
            MedKitCollectedGlowSpread,
            MedKitCollectedGlowSpeedMin,
            MedKitCollectedGlowSpeedMax,
            MedKitCollectedGlowLifeMin,
            MedKitCollectedGlowLifeMax,
            MedKitCollectedGlowSizeMin,
            MedKitCollectedGlowSizeMax,
            MedKitColor,
            MedKitCollectedGlowUpward);
    }

    private static void SpawnImpact(Vector3 position, Vector3 normal, Color color, float scale, bool critical)
    {
        Vector3 direction = normal.sqrMagnitude > MinSqrMagnitude ? normal.normalized : Vector3.up;
        Color bright = Color.Lerp(color, Color.white, BrightMix);
        float sizeScale = critical ? CriticalSizeScale : NormalSizeScale;

        SpawnBillboardFlash(
            VfxAssets.AdditiveStar,
            position,
            bright,
            ImpactStarStartSize * scale * sizeScale,
            ImpactStarEndSize * scale * sizeScale,
            ImpactStarDuration,
            ImpactStarAlpha,
            Random.Range(0f, FullCircleDegrees));
        SpawnBillboardFlash(
            VfxAssets.AdditiveSoftDot,
            position,
            color,
            ImpactDotStartSize * scale,
            ImpactDotEndSize * scale,
            ImpactDotDuration,
            ImpactDotAlpha,
            0f);

        if (critical)
        {
            SpawnBillboardFlash(
                VfxAssets.AdditiveRing,
                position,
                Color.Lerp(color, Color.white, RingBrightMix),
                ImpactRingStartSize * scale,
                ImpactRingEndSize * scale,
                ImpactRingDuration,
                ImpactRingAlpha,
                0f);
        }

        EmitSparkBurst(
            position,
            direction,
            critical ? ImpactCritSparkCone : ImpactSparkCone,
            critical ? CritSparkCount : HitSparkCount,
            ImpactSparkSpeedMin,
            critical ? ImpactCritSparkSpeedMax : ImpactSparkSpeedMax,
            ImpactSparkLifeMin,
            ImpactSparkLifeMax,
            ImpactSparkSizeMin,
            ImpactSparkSizeMax,
            bright,
            ImpactSparkUpward);
        EmitGlowBurst(
            position,
            critical ? CritGlowCount : HitGlowCount,
            ImpactGlowSpread,
            ImpactGlowSpeedMin,
            critical ? ImpactCritGlowSpeedMax : ImpactGlowSpeedMax,
            ImpactGlowLifeMin,
            ImpactGlowLifeMax,
            ImpactGlowSizeMin,
            ImpactGlowSizeMax,
            color,
            ImpactGlowUpward);
    }

    private static void SpawnBillboardFlash(
        Material material,
        Vector3 position,
        Color color,
        float startSize,
        float endSize,
        float duration,
        float startAlpha,
        float angle)
    {
        VfxSpriteConfig config = new VfxSpriteConfig();
        config.Mesh = VfxAssets.BillboardQuad;
        config.Material = material;
        config.Color = color;
        config.Position = position;
        config.Angle = angle;
        config.Kind = VfxSpriteKind.BillboardFlash;
        config.StartSize = startSize;
        config.EndSize = endSize;
        config.Duration = Mathf.Max(MinDuration, duration);
        config.StartAlpha = startAlpha;
        config.EndAlpha = 0f;
        config.Spin = 0f;
        Manager.PlaySprite(config);
    }

    private static void SpawnGroundDisc(
        Vector3 groundPosition,
        float startRadius,
        float endRadius,
        float duration,
        Color color,
        float startAlpha,
        float endAlpha,
        float pulseAmplitude,
        float pulseFrequency)
    {
        VfxSpriteConfig config = new VfxSpriteConfig();
        config.Mesh = VfxAssets.GroundQuad;
        config.Material = VfxAssets.AdditiveDisc;
        config.Color = color;
        config.Position = groundPosition;
        config.Angle = 0f;
        config.Kind = VfxSpriteKind.GroundFill;
        config.StartSize = Mathf.Max(MinRadius, startRadius) * DiscDiameterFactor;
        config.EndSize = Mathf.Max(MinRadius, endRadius) * DiscDiameterFactor;
        config.Duration = Mathf.Max(MinDuration, duration);
        config.StartAlpha = startAlpha;
        config.EndAlpha = endAlpha;
        config.PulseAmplitude = pulseAmplitude;
        config.PulseFrequency = pulseFrequency;
        Manager.PlaySprite(config);
    }

    private static void SpawnGroundRipple(
        Vector3 groundPosition,
        float startRadius,
        float endRadius,
        float duration,
        Color color,
        float startAlpha,
        float pulseAmplitude,
        float pulseFrequency)
    {
        VfxSpriteConfig config = new VfxSpriteConfig();
        config.Mesh = VfxAssets.GroundQuad;
        config.Material = VfxAssets.AdditiveRing;
        config.Color = color;
        config.Position = groundPosition;
        config.Angle = 0f;
        config.Kind = VfxSpriteKind.GroundRing;
        config.StartSize = Mathf.Max(MinRadius, startRadius) * RingDiameterFactor;
        config.EndSize = Mathf.Max(MinRadius, endRadius) * RingDiameterFactor;
        config.Duration = Mathf.Max(MinDuration, duration);
        config.StartAlpha = startAlpha;
        config.EndAlpha = 0f;
        config.PulseAmplitude = pulseAmplitude;
        config.PulseFrequency = pulseFrequency;
        Manager.PlaySprite(config);
    }

    private static void SpawnSectorFill(
        Vector3 groundPosition,
        Vector3 forward,
        float startRadius,
        float endRadius,
        float halfAngleDegrees,
        float duration,
        Color color,
        float startAlpha,
        float endAlpha,
        float pulseAmplitude,
        float pulseFrequency)
    {
        Vector3 flatForward = NormalizeFlatDirection(forward, Vector3.forward);
        VfxSpriteConfig config = new VfxSpriteConfig();
        config.Mesh = VfxAssets.GetSectorMesh(halfAngleDegrees);
        config.Material = VfxAssets.AdditiveWhite;
        config.Color = color;
        config.Position = groundPosition;
        config.Angle = Mathf.Atan2(flatForward.x, flatForward.z) * Mathf.Rad2Deg;
        config.Kind = VfxSpriteKind.GroundFill;
        config.StartSize = Mathf.Max(MinRadius, startRadius);
        config.EndSize = Mathf.Max(MinRadius, endRadius);
        config.Duration = Mathf.Max(MinDuration, duration);
        config.StartAlpha = startAlpha;
        config.EndAlpha = endAlpha;
        config.PulseAmplitude = pulseAmplitude;
        config.PulseFrequency = pulseFrequency;
        Manager.PlaySprite(config);
    }

    private static void EmitSparkBurst(
        Vector3 origin,
        Vector3 direction,
        float cone,
        int count,
        float minSpeed,
        float maxSpeed,
        float minLifetime,
        float maxLifetime,
        float minSize,
        float maxSize,
        Color color,
        float upwardBias)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 spread = direction.sqrMagnitude > MinSqrMagnitude
                ? direction.normalized + Random.insideUnitSphere * cone
                : Random.insideUnitSphere;
            Vector3 directionNormalized = spread.sqrMagnitude > MinSqrMagnitude ? spread.normalized : Vector3.up;
            float speed = Random.Range(minSpeed, maxSpeed);
            Vector3 velocity = directionNormalized * speed + Vector3.up * speed * upwardBias;
            Manager.EmitSpark(
                origin,
                velocity,
                color,
                Random.Range(minSize, maxSize),
                Random.Range(minLifetime, maxLifetime));
        }
    }

    private static void EmitGlowBurst(
        Vector3 origin,
        int count,
        float spreadRadius,
        float minSpeed,
        float maxSpeed,
        float minLifetime,
        float maxLifetime,
        float minSize,
        float maxSize,
        Color color,
        float upwardBias)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 position = origin + Random.insideUnitSphere * spreadRadius;
            Vector3 direction = Random.onUnitSphere;
            float speed = Random.Range(minSpeed, maxSpeed);
            Vector3 velocity = direction * speed + Vector3.up * speed * upwardBias;
            Manager.EmitGlow(
                position,
                velocity,
                color,
                Random.Range(minSize, maxSize),
                Random.Range(minLifetime, maxLifetime));
        }
    }

    private static void EmitSmokeBurst(
        Vector3 origin,
        int count,
        float spreadRadius,
        float minSpeed,
        float maxSpeed,
        float minLifetime,
        float maxLifetime,
        float minSize,
        float maxSize,
        Color color)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 position = origin + Random.insideUnitSphere * spreadRadius;
            Vector3 direction = new Vector3(
                Random.Range(-SmokeDirectionSide, SmokeDirectionSide),
                Random.Range(SmokeDirectionMinY, SmokeDirectionMaxY),
                Random.Range(-SmokeDirectionSide, SmokeDirectionSide)).normalized;
            Vector3 velocity = direction * Random.Range(minSpeed, maxSpeed);
            Manager.EmitSmoke(
                position,
                velocity,
                color,
                Random.Range(minSize, maxSize),
                Random.Range(minLifetime, maxLifetime));
        }
    }

    private static void EmitSectorBurst(
        Vector3 ground,
        Vector3 forward,
        float halfAngleDegrees,
        float radius,
        int count,
        float minSpeed,
        float maxSpeed,
        float minLifetime,
        float maxLifetime,
        float minSize,
        float maxSize,
        Color color)
    {
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(-halfAngleDegrees, halfAngleDegrees) * Mathf.Deg2Rad;
            Vector3 direction = forward * Mathf.Cos(angle) + right * Mathf.Sin(angle);
            float distance = Random.Range(SectorSparkDistanceMin, SectorSparkDistanceMax) * radius;
            Vector3 origin = ground
                + direction * distance
                + Vector3.up * Random.Range(SectorSparkHeightMin, SectorSparkHeightMax);
            Vector3 velocity = direction * Random.Range(minSpeed, maxSpeed)
                + Vector3.up * Random.Range(SectorSparkUpMin, SectorSparkUpMax) * maxSpeed * SectorSparkUpFactor
                + Random.insideUnitSphere * SectorSparkJitter;
            Manager.EmitSpark(
                origin,
                velocity,
                color,
                Random.Range(minSize, maxSize),
                Random.Range(minLifetime, maxLifetime));
        }
    }

    private static void EmitSectorGlowBurst(
        Vector3 ground,
        Vector3 forward,
        float halfAngleDegrees,
        float radius,
        int count,
        float minSpeed,
        float maxSpeed,
        float minLifetime,
        float maxLifetime,
        float minSize,
        float maxSize,
        Color color)
    {
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(-halfAngleDegrees, halfAngleDegrees) * Mathf.Deg2Rad;
            Vector3 direction = forward * Mathf.Cos(angle) + right * Mathf.Sin(angle);
            float distance = Random.Range(SectorGlowDistanceMin, SectorGlowDistanceMax) * radius;
            Vector3 origin = ground
                + direction * distance
                + Vector3.up * Random.Range(SectorGlowHeightMin, SectorGlowHeightMax);
            Vector3 velocity = direction * Random.Range(minSpeed, maxSpeed)
                + Vector3.up * Random.Range(SectorGlowUpMin, SectorGlowUpMax);
            Manager.EmitGlow(
                origin,
                velocity,
                color,
                Random.Range(minSize, maxSize),
                Random.Range(minLifetime, maxLifetime));
        }
    }

    private static void EmitSectorSmokeBurst(
        Vector3 ground,
        Vector3 forward,
        float halfAngleDegrees,
        float radius,
        int count,
        Color color)
    {
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(-halfAngleDegrees, halfAngleDegrees) * Mathf.Deg2Rad;
            Vector3 direction = forward * Mathf.Cos(angle) + right * Mathf.Sin(angle);
            float distance = Random.Range(SectorSmokeDistanceMin, SectorSmokeDistanceMax) * radius;
            Vector3 origin = ground
                + direction * distance
                + Vector3.up * Random.Range(SectorSmokeHeightMin, SectorSmokeHeightMax);
            Vector3 velocity = direction * Random.Range(SectorSmokeSpeedMin, SectorSmokeSpeedMax)
                + Vector3.up * Random.Range(SectorSmokeUpMin, SectorSmokeUpMax);
            Manager.EmitSmoke(
                origin,
                velocity,
                color,
                Random.Range(radius * SectorSmokeSizeMin, radius * SectorSmokeSizeMax),
                Random.Range(SectorSmokeLifeMin, SectorSmokeLifeMax));
        }
    }

    private static Vector3 GroundPoint(Vector3 position)
    {
        return new Vector3(position.x, position.y + GroundOffset, position.z);
    }

    private static Vector3 NormalizeFlatDirection(Vector3 direction, Vector3 fallback)
    {
        Vector3 flat = new Vector3(direction.x, 0f, direction.z);

        if (flat.sqrMagnitude < MinSqrMagnitude)
            return fallback;

        return flat.normalized;
    }

    private static Color SmokeTint(Color color)
    {
        return new Color(
            Mathf.Lerp(SmokeColor.r, color.r, SmokeTintMix),
            Mathf.Lerp(SmokeColor.g, color.g, SmokeTintMix),
            Mathf.Lerp(SmokeColor.b, color.b, SmokeTintMix),
            SmokeColor.a);
    }
}
