using System;
using UnityEngine;

[Serializable]
public sealed class MetaProgressionData
{
    [SerializeField] private int _metaLevel = 1;
    [SerializeField] private int _currentExperience;
    [SerializeField] private int _requiredExperience = 100;
    [SerializeField] private int _storyLineIndex;
    [SerializeField] private int _storyLineCount = 5;
    [SerializeField] private float _bonusDamage;
    [SerializeField] private float _bonusMoveSpeed;
    [SerializeField] private float _bonusAttackSpeed;
    [SerializeField] private float _bonusArmor;
    [SerializeField] private float _bonusHealth;
    [SerializeField] private float _bonusDodge;
    [SerializeField] private float _bonusRunExperience;
    [SerializeField] private int _availableBonuses;
    // Намеренно без инициализатора: старые сейвы читаются как версия 0.
    [SerializeField] private int _saveVersion;

    public int MetaLevel
    {
        get => _metaLevel;
        set => _metaLevel = Mathf.Max(1, value);
    }

    public int CurrentExperience
    {
        get => _currentExperience;
        set => _currentExperience = Mathf.Max(0, value);
    }

    public int RequiredExperience
    {
        get => _requiredExperience;
        set => _requiredExperience = Mathf.Max(1, value);
    }

    public int StoryLineIndex
    {
        get => _storyLineIndex;
        set => _storyLineIndex = Mathf.Max(0, value);
    }

    public int StoryLineCount
    {
        get => _storyLineCount;
        set => _storyLineCount = Mathf.Max(1, value);
    }

    public float BonusDamage
    {
        get => _bonusDamage;
        set => _bonusDamage = SanitizeBonus(value);
    }

    public float BonusMoveSpeed
    {
        get => _bonusMoveSpeed;
        set => _bonusMoveSpeed = SanitizeBonus(value);
    }

    public float BonusAttackSpeed
    {
        get => _bonusAttackSpeed;
        set => _bonusAttackSpeed = SanitizeBonus(value);
    }

    public float BonusArmor
    {
        get => _bonusArmor;
        set => _bonusArmor = SanitizeBonus(value);
    }

    public float BonusHealth
    {
        get => _bonusHealth;
        set => _bonusHealth = SanitizeBonus(value);
    }

    public float BonusDodge
    {
        get => _bonusDodge;
        set => _bonusDodge = SanitizeBonus(value);
    }

    public float BonusRunExperience
    {
        get => _bonusRunExperience;
        set => _bonusRunExperience = SanitizeBonus(value);
    }

    public int AvailableBonuses
    {
        get => _availableBonuses;
        set => _availableBonuses = Mathf.Max(0, value);
    }

    public int SaveVersion
    {
        get => _saveVersion;
        set => _saveVersion = Mathf.Max(0, value);
    }

    /// <summary>
    /// Приводит данные к допустимым значениям. Нужен после десериализации:
    /// JsonUtility пишет напрямую в поля и не вызывает property-сеттеры.
    /// </summary>
    internal void Normalize()
    {
        _metaLevel = Mathf.Max(1, _metaLevel);
        _requiredExperience = Mathf.Max(1, _requiredExperience);
        // Инвариант: опыт меньше порога, иначе AddExperience зациклится на повреждённом сейве.
        _currentExperience = Mathf.Clamp(_currentExperience, 0, _requiredExperience - 1);
        _storyLineCount = Mathf.Max(1, _storyLineCount);
        _storyLineIndex = Mathf.Clamp(_storyLineIndex, 0, _storyLineCount);
        _bonusDamage = SanitizeBonus(_bonusDamage);
        _bonusMoveSpeed = SanitizeBonus(_bonusMoveSpeed);
        _bonusAttackSpeed = SanitizeBonus(_bonusAttackSpeed);
        _bonusArmor = SanitizeBonus(_bonusArmor);
        _bonusHealth = SanitizeBonus(_bonusHealth);
        _bonusDodge = SanitizeBonus(_bonusDodge);
        _bonusRunExperience = SanitizeBonus(_bonusRunExperience);
        _availableBonuses = Mathf.Max(0, _availableBonuses);
        _saveVersion = Mathf.Max(0, _saveVersion);
    }

    private static float SanitizeBonus(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
            return 0f;

        return Mathf.Max(0f, value);
    }
}

public sealed class MetaProgressionStore
{
    private const string SaveKey = "CosmoScavenger.MetaProgression.v1";
    private const string LegacySaveKey = "meta_progression";

    public MetaProgressionData Load()
    {
        if (TryLoad(SaveKey, out MetaProgressionData data))
            return data;

        if (TryLoad(LegacySaveKey, out data))
        {
            Save(data);
            return data;
        }

        return new MetaProgressionData();
    }

    public void Save(MetaProgressionData data)
    {
        if (data == null)
            return;

        data.Normalize();
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    private static bool TryLoad(string key, out MetaProgressionData data)
    {
        data = null;

        if (!PlayerPrefs.HasKey(key))
            return false;

        string json = PlayerPrefs.GetString(key, string.Empty);

        if (string.IsNullOrEmpty(json))
            return false;

        try
        {
            data = JsonUtility.FromJson<MetaProgressionData>(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[MetaProgressionStore] Повреждено сохранение, начинается заново: {e.Message}");
            return false;
        }

        if (data == null)
            return false;

        data.Normalize();
        return true;
    }
}
