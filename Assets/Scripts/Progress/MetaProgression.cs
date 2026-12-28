using System;
using UnityEngine;

public sealed class MetaProgression : MonoBehaviour
{
    public const int CurrentSaveVersion = 4;

    private const int InitialLevel = 1;
    private const int BaseExperienceRequirement = 100;
    private const int RequirementIncrease = 50;
    private const float SaveDelay = 1f;
    private const int FirstSaveVersionWithBonuses = 2;
    private const double RoundOffset = 0.5;

    [SerializeField] private int _completedLevels;
    [SerializeField] private float _bonusDamage;
    [SerializeField] private float _bonusMoveSpeed;
    [SerializeField] private float _bonusAttackSpeed;
    [SerializeField] private float _bonusArmor;
    [SerializeField] private float _bonusHealth;
    [SerializeField] private float _bonusDodge;
    [SerializeField] private float _bonusRunExperience;
    [SerializeField] private float _bonusAttackRadius;
    [SerializeField] private float _bonusMagazineSize;
    [SerializeField] private float _bonusReloadSpeed;
    [SerializeField] private float _bonusCritChance;
    [SerializeField] private float _bonusPierce;
    [SerializeField] private float _bonusHealthRegeneration;
    [SerializeField] private float _bonusVampirism;
    [SerializeField] private int _availableBonuses;

    private readonly MetaProgressionStore _store = new MetaProgressionStore();
    private readonly LevelTrack _experience = new LevelTrack(InitialLevel, BaseExperienceRequirement, RequirementIncrease);

    private DebouncedSaveScheduler _saveScheduler;

    public static MetaProgression Instance { get; private set; }

    public int MetaLevel => _experience.Level;

    public int CurrentExperience => _experience.CurrentExperience;

    public int RequiredExperience => _experience.RequiredExperience;

    public float ExperienceProgress => _experience.Progress;

    public int CompletedLevels => _completedLevels;

    public int CollectedParts => _completedLevels;

    public int TotalLevels => StoryModeSession.TotalLevels;

    public int MaxUnlockedLevel => Mathf.Min(StoryModeSession.TotalLevels, _completedLevels + 1);

    public bool IsStoryFinished => _completedLevels >= StoryModeSession.TotalLevels;

    public float BonusDamage => _bonusDamage;

    public float BonusMoveSpeed => _bonusMoveSpeed;

    public float BonusAttackSpeed => _bonusAttackSpeed;

    public float BonusArmor => _bonusArmor;

    public float BonusHealth => _bonusHealth;

    public float BonusDodge => _bonusDodge;

    public float BonusRunExperience => _bonusRunExperience;

    public float BonusAttackRadius => _bonusAttackRadius;

    public float BonusMagazineSize => _bonusMagazineSize;

    public float BonusReloadSpeed => _bonusReloadSpeed;

    public float BonusCritChance => _bonusCritChance;

    public float BonusPierce => _bonusPierce;

    public float BonusHealthRegeneration => _bonusHealthRegeneration;

    public float BonusVampirism => _bonusVampirism;

    public int AvailableBonuses => _availableBonuses;

    public event Action Changed;

    public event Action MetaLevelIncreased;

    public event Action<int> LevelCompleted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Instance != null)
            return;

        GameObject holder = new GameObject(nameof(MetaProgression));
        DontDestroyOnLoad(holder);

        MetaProgression progression = holder.AddComponent<MetaProgression>();
        Instance = progression;
        progression.Restore(progression._store.Load());
    }

    private void Awake()
    {
        _experience.LevelIncreased += OnLevelIncreased;
        _saveScheduler = new DebouncedSaveScheduler(SaveToStore, SaveDelay);
    }

    private void Update()
    {
        _saveScheduler.Tick(Time.unscaledTime);
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            FlushSave();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus == false)
            FlushSave();
    }

    private void OnApplicationQuit()
    {
        FlushSave();
    }

    private void OnDestroy()
    {
        FlushSave();

        _experience.LevelIncreased -= OnLevelIncreased;
        _saveScheduler = null;

        if (Instance == this)
            Instance = null;

        Changed = null;
        MetaLevelIncreased = null;
        LevelCompleted = null;
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0)
            return;

        int totalAmount = CalculateExperienceGain(amount);

        _experience.Add(totalAmount);

        long totalBonuses = (long)_availableBonuses + totalAmount;
        _availableBonuses = totalBonuses > int.MaxValue ? int.MaxValue : (int)totalBonuses;

        NotifyChanged();
    }

    public int CalculateExperienceGain(int amount)
    {
        if (amount <= 0)
            return 0;

        if ((_bonusRunExperience > 0f) == false)
            return amount;

        double scaled = amount * (1.0 + _bonusRunExperience);

        if (double.IsNaN(scaled))
            return amount;

        if (scaled >= int.MaxValue)
            return int.MaxValue;

        return Mathf.Max(1, (int)Math.Floor(scaled + RoundOffset));
    }

    public float GetBonus(PermanentBonus bonus)
    {
        switch (bonus)
        {
            case PermanentBonus.Damage:
                return _bonusDamage;
            case PermanentBonus.MoveSpeed:
                return _bonusMoveSpeed;
            case PermanentBonus.AttackSpeed:
                return _bonusAttackSpeed;
            case PermanentBonus.Armor:
                return _bonusArmor;
            case PermanentBonus.Health:
                return _bonusHealth;
            case PermanentBonus.Dodge:
                return _bonusDodge;
            case PermanentBonus.RunExperience:
                return _bonusRunExperience;
            case PermanentBonus.AttackRadius:
                return _bonusAttackRadius;
            case PermanentBonus.MagazineSize:
                return _bonusMagazineSize;
            case PermanentBonus.ReloadSpeed:
                return _bonusReloadSpeed;
            case PermanentBonus.CritChance:
                return _bonusCritChance;
            case PermanentBonus.Pierce:
                return _bonusPierce;
            case PermanentBonus.HealthRegeneration:
                return _bonusHealthRegeneration;
            case PermanentBonus.Vampirism:
                return _bonusVampirism;
            default:
                return 0f;
        }
    }

    public int GetUpgradeLevel(PermanentBonus bonus, float amountPerLevel)
    {
        if ((amountPerLevel > 0f) == false || float.IsInfinity(amountPerLevel))
            return 0;

        return Mathf.Max(0, Mathf.RoundToInt(GetBonus(bonus) / amountPerLevel));
    }

    public bool TryPurchaseUpgrade(PermanentBonus bonus, float amountPerLevel, int price)
    {
        if ((amountPerLevel > 0f) == false || float.IsInfinity(amountPerLevel))
            return false;

        if (price <= 0 || _availableBonuses < price)
            return false;

        _availableBonuses -= price;
        AddBonusValue(bonus, amountPerLevel);
        NotifyChanged();
        return true;
    }

    public bool CompleteLevel(int level)
    {
        if (StoryModeSession.IsValidLevel(level) == false)
            return false;

        if (level != _completedLevels + 1)
            return false;

        _completedLevels = level;
        LevelCompleted?.Invoke(level);
        NotifyChanged();
        return true;
    }

    public bool IsLevelCompleted(int level)
    {
        return StoryModeSession.IsValidLevel(level) && level <= _completedLevels;
    }

    public bool IsLevelUnlocked(int level)
    {
        return StoryModeSession.IsValidLevel(level) && level <= MaxUnlockedLevel;
    }

    public void ResetToBase()
    {
        _experience.Reset();
        _completedLevels = 0;
        _bonusDamage = 0f;
        _bonusMoveSpeed = 0f;
        _bonusAttackSpeed = 0f;
        _bonusArmor = 0f;
        _bonusHealth = 0f;
        _bonusDodge = 0f;
        _bonusRunExperience = 0f;
        _bonusAttackRadius = 0f;
        _bonusMagazineSize = 0f;
        _bonusReloadSpeed = 0f;
        _bonusCritChance = 0f;
        _bonusPierce = 0f;
        _bonusHealthRegeneration = 0f;
        _bonusVampirism = 0f;
        _availableBonuses = 0;

        NotifyChanged();
        FlushSave();
    }

    private static float SanitizeBonus(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
            return 0f;

        return Mathf.Max(0f, value);
    }

    private void AddBonusValue(PermanentBonus bonus, float amount)
    {
        if (amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount))
            return;

        switch (bonus)
        {
            case PermanentBonus.Damage:
                _bonusDamage += amount;
                break;
            case PermanentBonus.MoveSpeed:
                _bonusMoveSpeed += amount;
                break;
            case PermanentBonus.AttackSpeed:
                _bonusAttackSpeed += amount;
                break;
            case PermanentBonus.Armor:
                _bonusArmor += amount;
                break;
            case PermanentBonus.Health:
                _bonusHealth += amount;
                break;
            case PermanentBonus.Dodge:
                _bonusDodge += amount;
                break;
            case PermanentBonus.RunExperience:
                _bonusRunExperience += amount;
                break;
            case PermanentBonus.AttackRadius:
                _bonusAttackRadius += amount;
                break;
            case PermanentBonus.MagazineSize:
                _bonusMagazineSize += amount;
                break;
            case PermanentBonus.ReloadSpeed:
                _bonusReloadSpeed += amount;
                break;
            case PermanentBonus.CritChance:
                _bonusCritChance += amount;
                break;
            case PermanentBonus.Pierce:
                _bonusPierce += amount;
                break;
            case PermanentBonus.HealthRegeneration:
                _bonusHealthRegeneration += amount;
                break;
            case PermanentBonus.Vampirism:
                _bonusVampirism += amount;
                break;
        }
    }

    private void NotifyChanged()
    {
        _saveScheduler.MarkDirty(Time.unscaledTime);
        Changed?.Invoke();
    }

    private void FlushSave()
    {
        _saveScheduler?.Flush();
    }

    private void SaveToStore()
    {
        _store.Save(Capture());
    }

    private void OnLevelIncreased()
    {
        MetaLevelIncreased?.Invoke();
    }

    private MetaProgressionData Capture()
    {
        MetaProgressionData data = new MetaProgressionData();
        data.MetaLevel = _experience.Level;
        data.CurrentExperience = _experience.CurrentExperience;
        data.RequiredExperience = _experience.RequiredExperience;
        data.CompletedLevels = _completedLevels;
        data.BonusDamage = _bonusDamage;
        data.BonusMoveSpeed = _bonusMoveSpeed;
        data.BonusAttackSpeed = _bonusAttackSpeed;
        data.BonusArmor = _bonusArmor;
        data.BonusHealth = _bonusHealth;
        data.BonusDodge = _bonusDodge;
        data.BonusRunExperience = _bonusRunExperience;
        data.BonusAttackRadius = _bonusAttackRadius;
        data.BonusMagazineSize = _bonusMagazineSize;
        data.BonusReloadSpeed = _bonusReloadSpeed;
        data.BonusCritChance = _bonusCritChance;
        data.BonusPierce = _bonusPierce;
        data.BonusHealthRegeneration = _bonusHealthRegeneration;
        data.BonusVampirism = _bonusVampirism;
        data.AvailableBonuses = _availableBonuses;
        data.SaveVersion = CurrentSaveVersion;
        return data;
    }

    private void Restore(MetaProgressionData data)
    {
        if (data == null)
            return;

        _experience.Restore(data.MetaLevel, data.CurrentExperience, data.RequiredExperience);
        _completedLevels = Mathf.Clamp(data.CompletedLevels, 0, StoryModeSession.TotalLevels);
        _bonusDamage = SanitizeBonus(data.BonusDamage);
        _bonusMoveSpeed = SanitizeBonus(data.BonusMoveSpeed);
        _bonusAttackSpeed = SanitizeBonus(data.BonusAttackSpeed);
        _bonusArmor = SanitizeBonus(data.BonusArmor);
        _bonusHealth = SanitizeBonus(data.BonusHealth);
        _bonusDodge = SanitizeBonus(data.BonusDodge);
        _bonusRunExperience = SanitizeBonus(data.BonusRunExperience);
        _bonusAttackRadius = SanitizeBonus(data.BonusAttackRadius);
        _bonusMagazineSize = SanitizeBonus(data.BonusMagazineSize);
        _bonusReloadSpeed = SanitizeBonus(data.BonusReloadSpeed);
        _bonusCritChance = SanitizeBonus(data.BonusCritChance);
        _bonusPierce = SanitizeBonus(data.BonusPierce);
        _bonusHealthRegeneration = SanitizeBonus(data.BonusHealthRegeneration);
        _bonusVampirism = SanitizeBonus(data.BonusVampirism);

        _availableBonuses = data.SaveVersion < FirstSaveVersionWithBonuses
            ? Mathf.Max(0, data.CurrentExperience)
            : Mathf.Max(0, data.AvailableBonuses);
    }
}

public enum PermanentBonus
{
    Damage,
    MoveSpeed,
    AttackSpeed,
    Armor,
    Health,
    Dodge,
    RunExperience,
    AttackRadius,
    MagazineSize,
    ReloadSpeed,
    CritChance,
    Pierce,
    HealthRegeneration,
    Vampirism
}
