using UnityEngine;

public sealed class PermanentBonusApplier : MonoBehaviour
{
    [SerializeField] private Player _player;

    private MetaProgression _progression;
    private Player _appliedPlayer;
    private float _appliedDamage;
    private float _appliedMoveSpeed;
    private float _appliedAttackSpeed;
    private float _appliedArmor;
    private float _appliedHealth;
    private float _appliedDodge;
    private float _appliedAttackRadius;
    private int _appliedMagazineSize;
    private float _appliedReloadSpeed;
    private float _appliedCritChance;
    private int _appliedPierce;
    private float _appliedHealthRegeneration;
    private float _appliedVampirism;
    private bool _started;

    private void OnEnable()
    {
        _progression = MetaProgression.Instance;

        if (_progression == null)
        {
            Debug.LogError($"[{nameof(PermanentBonusApplier)}] {nameof(MetaProgression)} не инициализирована.", this);
            return;
        }

        _progression.Changed += OnProgressionChanged;

        if (_started)
            Apply(_progression);
    }

    private void Start()
    {
        _started = true;

        if (_progression != null)
            Apply(_progression);
    }

    private void OnDisable()
    {
        if (_progression != null)
            _progression.Changed -= OnProgressionChanged;
    }

    private void OnProgressionChanged()
    {
        Apply(_progression);
    }

    private void Apply(MetaProgression progression)
    {
        if (progression == null)
            return;

        if (_player == null)
        {
            Debug.LogError($"[{nameof(PermanentBonusApplier)}] Поле _player не назначено в Inspector.", this);
            return;
        }

        if (_appliedPlayer != _player)
            ResetAppliedBonuses();

        float damageDelta = progression.BonusDamage - _appliedDamage;
        if (damageDelta != 0f)
        {
            _player.IncreaseDamage(damageDelta);
            _appliedDamage = progression.BonusDamage;
        }

        float moveSpeedPercent = IncreasePercent(_appliedMoveSpeed, progression.BonusMoveSpeed);
        if (moveSpeedPercent != 0f)
        {
            _player.IncreaseMoveSpeed(moveSpeedPercent);
            _appliedMoveSpeed = progression.BonusMoveSpeed;
        }

        float attackSpeedPercent = DecreaseDelayPercent(_appliedAttackSpeed, progression.BonusAttackSpeed);
        if (attackSpeedPercent != 0f)
        {
            _player.IncreaseAttackSpeed(attackSpeedPercent);
            _appliedAttackSpeed = progression.BonusAttackSpeed;
        }

        float armorDelta = progression.BonusArmor - _appliedArmor;
        if (armorDelta != 0f)
        {
            _player.IncreaseArmor(armorDelta);
            _appliedArmor = progression.BonusArmor;
        }

        float healthPercent = IncreasePercent(_appliedHealth, progression.BonusHealth);
        if (healthPercent != 0f)
        {
            _player.IncreaseMaxHealth(healthPercent);
            _appliedHealth = progression.BonusHealth;
        }

        float dodgeDelta = progression.BonusDodge - _appliedDodge;
        if (dodgeDelta != 0f)
        {
            _player.IncreaseDodgeChance(dodgeDelta);
            _appliedDodge = progression.BonusDodge;
        }

        float attackRadiusPercent = IncreasePercent(_appliedAttackRadius, progression.BonusAttackRadius);
        if (attackRadiusPercent != 0f)
        {
            _player.IncreaseAttackRadius(attackRadiusPercent);
            _appliedAttackRadius = progression.BonusAttackRadius;
        }

        int magazineSize = Mathf.RoundToInt(progression.BonusMagazineSize);
        int magazineDelta = magazineSize - _appliedMagazineSize;
        if (magazineDelta != 0)
        {
            _player.IncreaseAllMagazineSizes(magazineDelta);
            _appliedMagazineSize = magazineSize;
        }

        float reloadSpeedPercent = DecreaseDelayPercent(_appliedReloadSpeed, progression.BonusReloadSpeed);
        if (reloadSpeedPercent != 0f)
        {
            _player.IncreaseReloadSpeed(reloadSpeedPercent);
            _appliedReloadSpeed = progression.BonusReloadSpeed;
        }

        float critChanceDelta = progression.BonusCritChance - _appliedCritChance;
        if (critChanceDelta != 0f)
        {
            _player.IncreaseCritChance(critChanceDelta);
            _appliedCritChance = progression.BonusCritChance;
        }

        int pierce = Mathf.RoundToInt(progression.BonusPierce);
        int pierceDelta = pierce - _appliedPierce;
        if (pierceDelta != 0)
        {
            _player.AddPierce(pierceDelta);
            _appliedPierce = pierce;
        }

        float healthRegenerationDelta = progression.BonusHealthRegeneration - _appliedHealthRegeneration;
        if (healthRegenerationDelta != 0f)
        {
            _player.IncreaseHealthRegeneration(healthRegenerationDelta);
            _appliedHealthRegeneration = progression.BonusHealthRegeneration;
        }

        float vampirismDelta = progression.BonusVampirism - _appliedVampirism;
        if (vampirismDelta != 0f)
        {
            _player.IncreaseVampirism(vampirismDelta);
            _appliedVampirism = progression.BonusVampirism;
        }
    }

    private static float IncreasePercent(float applied, float total)
    {
        float fromFactor = 1f + applied;

        if (fromFactor <= 0f)
            return 0f;

        return (1f + total) / fromFactor - 1f;
    }

    private static float DecreaseDelayPercent(float applied, float total)
    {
        float fromFactor = 1f - applied;

        if (fromFactor <= 0f)
            return 0f;

        return 1f - (1f - total) / fromFactor;
    }

    private void ResetAppliedBonuses()
    {
        _appliedPlayer = _player;
        _appliedDamage = 0f;
        _appliedMoveSpeed = 0f;
        _appliedAttackSpeed = 0f;
        _appliedArmor = 0f;
        _appliedHealth = 0f;
        _appliedDodge = 0f;
        _appliedAttackRadius = 0f;
        _appliedMagazineSize = 0;
        _appliedReloadSpeed = 0f;
        _appliedCritChance = 0f;
        _appliedPierce = 0;
        _appliedHealthRegeneration = 0f;
        _appliedVampirism = 0f;
    }
}
