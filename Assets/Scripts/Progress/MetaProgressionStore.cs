using System;
using UnityEngine;

[Serializable]
public sealed class MetaProgressionData
{
    [SerializeField] private int _metaLevel = 1;
    [SerializeField] private int _currentExperience;
    [SerializeField] private int _requiredExperience = 100;
    [SerializeField] private int _storyLineIndex;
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

    public int CompletedLevels
    {
        get => _completedLevels;
        set => _completedLevels = Mathf.Clamp(value, 0, StoryModeSession.TotalLevels);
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

    public float BonusAttackRadius
    {
        get => _bonusAttackRadius;
        set => _bonusAttackRadius = SanitizeBonus(value);
    }

    public float BonusMagazineSize
    {
        get => _bonusMagazineSize;
        set => _bonusMagazineSize = SanitizeBonus(value);
    }

    public float BonusReloadSpeed
    {
        get => _bonusReloadSpeed;
        set => _bonusReloadSpeed = SanitizeBonus(value);
    }

    public float BonusCritChance
    {
        get => _bonusCritChance;
        set => _bonusCritChance = SanitizeBonus(value);
    }

    public float BonusPierce
    {
        get => _bonusPierce;
        set => _bonusPierce = SanitizeBonus(value);
    }

    public float BonusHealthRegeneration
    {
        get => _bonusHealthRegeneration;
        set => _bonusHealthRegeneration = SanitizeBonus(value);
    }

    public float BonusVampirism
    {
        get => _bonusVampirism;
        set => _bonusVampirism = SanitizeBonus(value);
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

    internal void Normalize()
    {
        _metaLevel = Mathf.Max(1, _metaLevel);
        _requiredExperience = Mathf.Max(1, _requiredExperience);
        _currentExperience = Mathf.Clamp(_currentExperience, 0, _requiredExperience - 1);

        if (_saveVersion < MetaProgression.CurrentSaveVersion)
        {
            _completedLevels = Mathf.Clamp(_storyLineIndex, 0, StoryModeSession.TotalLevels);
            _storyLineIndex = 0;
        }

        _completedLevels = Mathf.Clamp(_completedLevels, 0, StoryModeSession.TotalLevels);
        _bonusDamage = SanitizeBonus(_bonusDamage);
        _bonusMoveSpeed = SanitizeBonus(_bonusMoveSpeed);
        _bonusAttackSpeed = SanitizeBonus(_bonusAttackSpeed);
        _bonusArmor = SanitizeBonus(_bonusArmor);
        _bonusHealth = SanitizeBonus(_bonusHealth);
        _bonusDodge = SanitizeBonus(_bonusDodge);
        _bonusRunExperience = SanitizeBonus(_bonusRunExperience);
        _bonusAttackRadius = SanitizeBonus(_bonusAttackRadius);
        _bonusMagazineSize = SanitizeBonus(_bonusMagazineSize);
        _bonusReloadSpeed = SanitizeBonus(_bonusReloadSpeed);
        _bonusCritChance = SanitizeBonus(_bonusCritChance);
        _bonusPierce = SanitizeBonus(_bonusPierce);
        _bonusHealthRegeneration = SanitizeBonus(_bonusHealthRegeneration);
        _bonusVampirism = SanitizeBonus(_bonusVampirism);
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

        if (PlayerPrefs.HasKey(key) == false)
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
