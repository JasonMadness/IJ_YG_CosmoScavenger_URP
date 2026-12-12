using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Экран результатов забега: начисляет мета-награду ровно один раз
/// и предлагает начать заново или вернуться в меню.
/// </summary>
public sealed class RunResultsPresenter : MonoBehaviour
{
    private const float PausedTimeScale = 0f;
    private const float NormalTimeScale = 1f;

    [Header("Ссылки")]
    [SerializeField] private Waves _waves;
    [SerializeField] private Pause _pause;
    [SerializeField] private UpgradeSelectionView _upgradeSelection;

    [Header("Панель результатов")]
    [SerializeField] private GameObject _panel;
    [SerializeField] private Text _titleLabel;
    [SerializeField] private Text _rewardLabel;
    [SerializeField] private Text _progressLabel;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _menuButton;

    [Header("Сцены")]
    [SerializeField] private string _gameSceneName = "GameScene";
    [SerializeField] private string _menuSceneName = "MenuScene";

    [Header("Награда")]
    [SerializeField] private RunRewardSettings _rewardSettings = new();

    private bool _rewardGranted;

    private void Awake()
    {
        _rewardGranted = false;

        if (_panel != null)
            _panel.SetActive(false);
    }

    private void OnEnable()
    {
        if (_restartButton != null)
            _restartButton.onClick.AddListener(RestartRun);

        if (_menuButton != null)
            _menuButton.onClick.AddListener(ReturnToMenu);

        if (_waves != null)
            _waves.Ended += HandleRunEnded;
    }

    private void OnDisable()
    {
        if (_restartButton != null)
            _restartButton.onClick.RemoveListener(RestartRun);

        if (_menuButton != null)
            _menuButton.onClick.RemoveListener(ReturnToMenu);

        if (_waves != null)
            _waves.Ended -= HandleRunEnded;
    }

    private void HandleRunEnded(bool victory)
    {
        if (_rewardGranted)
            return;

        _rewardGranted = true;

        // Панель выбора улучшения не должна перекрывать результаты и снимать паузу.
        if (_upgradeSelection != null)
            _upgradeSelection.Hide();

        if (_pause != null)
            _pause.OnPauseNeeded();
        else
            Time.timeScale = PausedTimeScale;

        int kills = _waves != null ? _waves.Kills : 0;
        int completedWaves = _waves != null ? _waves.CompletedWaves : 0;
        RunReward reward = RunRewardCalculator.Calculate(kills, completedWaves, victory, _rewardSettings);

        MetaProgression progression = MetaProgression.Instance;
        ApplyReward(progression, victory, reward);
        ShowResults(victory, reward, progression);
    }

    private void ApplyReward(MetaProgression progression, bool victory, RunReward reward)
    {
        if (progression == null)
        {
            Debug.LogError($"[{nameof(RunResultsPresenter)}] {nameof(MetaProgression)} не инициализирована.", this);
            return;
        }

        progression.AddExperience(reward.TotalExperience);

        if (!victory)
            return;

        progression.AdvanceStory();

        if (_rewardSettings.VictoryBonusAmount > 0f)
            progression.AddBonus(_rewardSettings.VictoryBonus, _rewardSettings.VictoryBonusAmount);
    }

    private void ShowResults(bool victory, RunReward reward, MetaProgression progression)
    {
        if (_titleLabel != null)
            _titleLabel.text = victory ? "Победа" : "Поражение";

        if (_rewardLabel != null)
            _rewardLabel.text = BuildRewardText(reward);

        if (_progressLabel != null)
            _progressLabel.text = BuildProgressText(reward, progression);

        if (_panel != null)
            _panel.SetActive(true);
    }

    private string BuildRewardText(RunReward reward)
    {
        string victoryLine = reward.VictoryExperience > 0 ? "+" + reward.VictoryExperience : "—";

        return "Убийства: " + reward.Kills + " × " + _rewardSettings.ExperiencePerKill
               + " = +" + reward.ExperienceForKills + "\n"
               + "Пройдено волн: " + reward.CompletedWaves + " × " + _rewardSettings.ExperiencePerWave
               + " = +" + reward.ExperienceForWaves + "\n"
               + "Бонус за победу: " + victoryLine + "\n"
               + "Итого мета-опыта: +" + reward.TotalExperience;
    }

    private string BuildProgressText(RunReward reward, MetaProgression progression)
    {
        if (progression == null)
            return "Мета-прогрессия недоступна";

        int percent = Mathf.RoundToInt(progression.ExperienceProgress * 100f);

        string text = "Мета-уровень: " + progression.MetaLevel + "\n"
                      + "Опыт: " + progression.CurrentExperience + " / " + progression.RequiredExperience
                      + " (" + percent + "%)\n"
                      + "Сюжет: " + progression.StoryLineIndex + " / " + progression.StoryLineCount;

        if (reward.HasBonus && _rewardSettings.VictoryBonusAmount > 0f)
            text += "\nПостоянный бонус: " + FormatBonus(_rewardSettings.VictoryBonus, _rewardSettings.VictoryBonusAmount);

        return text;
    }

    private static string FormatBonus(PermanentBonus bonus, float amount)
    {
        switch (bonus)
        {
            case PermanentBonus.Damage:
                return "урон +" + PercentText(amount);
            case PermanentBonus.MoveSpeed:
                return "скорость передвижения +" + PercentText(amount);
            case PermanentBonus.AttackSpeed:
                return "скорость атаки +" + PercentText(amount);
            case PermanentBonus.Armor:
                return "броня +" + amount.ToString("0.##");
            default:
                return amount.ToString("0.##");
        }
    }

    private static string PercentText(float amount)
    {
        return Mathf.RoundToInt(amount * 100f) + "%";
    }

    private void RestartRun()
    {
        LoadScene(_gameSceneName);
    }

    private void ReturnToMenu()
    {
        LoadScene(_menuSceneName);
    }

    private static void LoadScene(string sceneName)
    {
        // В MenuScene может не быть Pause, поэтому время восстанавливаем здесь.
        Time.timeScale = NormalTimeScale;
        SceneManager.LoadScene(sceneName);
    }
}
