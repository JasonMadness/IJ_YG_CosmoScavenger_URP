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

        // Первое применение ждёт Start: Health.Awake должен успеть запомнить базовое здоровье.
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

        // Бонусы могли быть применены к другому экземпляру игрока — начинаем отсчёт заново,
        // иначе новый игрок останется без бонусов.
        if (_appliedPlayer != _player)
            ResetAppliedBonuses();

        float damageDelta = progression.BonusDamage - _appliedDamage;
        if (damageDelta != 0f)
        {
            _player.IncreaseDamage(damageDelta);
            _appliedDamage = progression.BonusDamage;
        }

        // Скорость передвижения и атаки в PlayerMover/Weapon перемножаются,
        // поэтому применяем отношение нового бонуса к уже применённому.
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
}
