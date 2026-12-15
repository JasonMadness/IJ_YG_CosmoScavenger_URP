using System;
using UnityEngine;

public sealed class MetaProgression : MonoBehaviour
{
    private const int InitialLevel = 1;
    private const int BaseExperienceRequirement = 100;
    private const int RequirementIncrease = 50;
    private const float SaveDelay = 1f;

    [SerializeField] private int _storyLineIndex;
    [SerializeField] private int _storyLineCount = 5;
    [SerializeField] private float _bonusDamage;
    [SerializeField] private float _bonusMoveSpeed;
    [SerializeField] private float _bonusAttackSpeed;
    [SerializeField] private float _bonusArmor;
    [SerializeField] private int _availableBonuses;

    private readonly MetaProgressionStore _store = new MetaProgressionStore();
    private readonly LevelTrack _experience = new LevelTrack(InitialLevel, BaseExperienceRequirement, RequirementIncrease);
    private DebouncedSaveScheduler _saveScheduler;

    public static MetaProgression Instance { get; private set; }

    public int MetaLevel => _experience.Level;

    public int CurrentExperience => _experience.CurrentExperience;

    public int RequiredExperience => _experience.RequiredExperience;

    public float ExperienceProgress => _experience.Progress;

    public int StoryLineIndex => _storyLineIndex;

    public int StoryLineCount => _storyLineCount;

    public bool IsStoryFinished => _storyLineIndex >= _storyLineCount;

    public float BonusDamage => _bonusDamage;

    public float BonusMoveSpeed => _bonusMoveSpeed;

    public float BonusAttackSpeed => _bonusAttackSpeed;

    public float BonusArmor => _bonusArmor;

    public int AvailableBonuses => _availableBonuses;

    public event Action Changed;

    public event Action MetaLevelIncreased;

    public event Action StoryAdvanced;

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

    public void AddExperience(int amount)
    {
        if (amount <= 0)
            return;

        _experience.Add(amount);

        // Награда за забег попадает и в баланс, который тратится в магазине.
        long totalBonuses = (long)_availableBonuses + amount;
        _availableBonuses = totalBonuses > int.MaxValue ? int.MaxValue : (int)totalBonuses;

        NotifyChanged();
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
            default:
                return 0f;
        }
    }

    public int GetUpgradeLevel(PermanentBonus bonus, float amountPerLevel)
    {
        if (!(amountPerLevel > 0f) || float.IsInfinity(amountPerLevel))
            return 0;

        return Mathf.Max(0, Mathf.RoundToInt(GetBonus(bonus) / amountPerLevel));
    }

    public bool TryPurchaseUpgrade(PermanentBonus bonus, float amountPerLevel, int price)
    {
        if (!(amountPerLevel > 0f) || float.IsInfinity(amountPerLevel))
            return false;

        if (price <= 0 || _availableBonuses < price)
            return false;

        _availableBonuses -= price;
        AddBonusValue(bonus, amountPerLevel);
        NotifyChanged();
        return true;
    }

    public void AdvanceStory()
    {
        if (IsStoryFinished)
            return;

        _storyLineIndex++;
        StoryAdvanced?.Invoke();
        NotifyChanged();
    }

    public void ResetToBase()
    {
        _experience.Reset();
        _storyLineIndex = 0;
        _bonusDamage = 0f;
        _bonusMoveSpeed = 0f;
        _bonusAttackSpeed = 0f;
        _bonusArmor = 0f;
        _availableBonuses = 0;

        NotifyChanged();
        FlushSave();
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
        }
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
        if (!hasFocus)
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
        StoryAdvanced = null;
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
        data.StoryLineIndex = _storyLineIndex;
        data.StoryLineCount = _storyLineCount;
        data.BonusDamage = _bonusDamage;
        data.BonusMoveSpeed = _bonusMoveSpeed;
        data.BonusAttackSpeed = _bonusAttackSpeed;
        data.BonusArmor = _bonusArmor;
        data.AvailableBonuses = _availableBonuses;
        data.SaveVersion = 2;
        return data;
    }

    private void Restore(MetaProgressionData data)
    {
        if (data == null)
            return;

        _experience.Restore(data.MetaLevel, data.CurrentExperience, data.RequiredExperience);
        _storyLineCount = Mathf.Max(1, data.StoryLineCount);
        _storyLineIndex = Mathf.Clamp(data.StoryLineIndex, 0, _storyLineCount);
        _bonusDamage = SanitizeBonus(data.BonusDamage);
        _bonusMoveSpeed = SanitizeBonus(data.BonusMoveSpeed);
        _bonusAttackSpeed = SanitizeBonus(data.BonusAttackSpeed);
        _bonusArmor = SanitizeBonus(data.BonusArmor);

        // В старых сейвах баланса не было: считаем доступным весь текущий опыт.
        _availableBonuses = data.SaveVersion < 2
            ? Mathf.Max(0, data.CurrentExperience)
            : Mathf.Max(0, data.AvailableBonuses);
    }

    private static float SanitizeBonus(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
            return 0f;

        return Mathf.Max(0f, value);
    }
}

public enum PermanentBonus
{
    Damage,
    MoveSpeed,
    AttackSpeed,
    Armor
}
