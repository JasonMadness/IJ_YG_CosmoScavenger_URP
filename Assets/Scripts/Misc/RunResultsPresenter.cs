using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class RunResultsPresenter : MonoBehaviour
{
    private const float PausedTimeScale = 0f;
    private const float NormalTimeScale = 1f;
    private const float PercentMultiplier = 100f;
    private const float CharacterTargetHeight = 1f;
    private const float MinPickupDelay = 0.1f;
    private const float MinResultsDelay = 0f;

    [Header("Ссылки")]
    [SerializeField] private Waves _waves;
    [SerializeField] private Pause _pause;
    [SerializeField] private UpgradeSelectionView _upgradeSelection;
    [SerializeField] private Player _player;
    [SerializeField] private VictoryBannerView _victoryBanner;

    [Header("Победа")]
    [SerializeField] private float _partPickupDelay = 2.5f;
    [SerializeField] private float _resultsDelayAfterPickup = 0.8f;

    [Header("Панель результатов")]
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _titleLabel;
    [SerializeField] private TMP_Text _rewardLabel;
    [SerializeField] private TMP_Text _progressLabel;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _mapButton;

    [Header("Сцены")]
    [SerializeField] private string _gameSceneName = "GameScene";
    [SerializeField] private string _mapSceneName = "LevelMapScene";
    [SerializeField] private string _menuSceneName = "MenuScene";

    [Header("Награда")]
    [SerializeField] private RunRewardSettings _rewardSettings = new();

    private PartPickup _partPickup;
    private RunReward _pendingReward;
    private int _level;
    private float _victoryTimer;
    private float _resultsTimer;
    private bool _runEnded;
    private bool _victorySequenceActive;
    private bool _resultsDelayActive;
    private bool _pendingVictory;
    private bool _pendingNewPart;
    private bool _rewardApplied;

    public bool IsRunEnded => _runEnded;

    public bool IsRewardApplied => _rewardApplied;

    private float PickupDelay => Mathf.Max(MinPickupDelay, _partPickupDelay);

    private float ResultsDelay => Mathf.Max(MinResultsDelay, _resultsDelayAfterPickup);

    private void Awake()
    {
        _runEnded = false;
        _rewardApplied = false;
        _victorySequenceActive = false;
        _resultsDelayActive = false;

        if (_panel != null)
            _panel.SetActive(false);

        if (_victoryBanner != null)
            _victoryBanner.Hide();
    }

    private void OnEnable()
    {
        if (_restartButton != null)
            _restartButton.onClick.AddListener(RestartRun);

        if (_mapButton != null)
            _mapButton.onClick.AddListener(OpenLevelMap);

        if (_waves != null)
            _waves.Ended += HandleRunEnded;
    }

    private void Update()
    {
        if (_victorySequenceActive)
        {
            TickVictorySequence();
            return;
        }

        if (_resultsDelayActive)
            TickResultsDelay();
    }

    private void OnDisable()
    {
        if (_restartButton != null)
            _restartButton.onClick.RemoveListener(RestartRun);

        if (_mapButton != null)
            _mapButton.onClick.RemoveListener(OpenLevelMap);

        if (_waves != null)
            _waves.Ended -= HandleRunEnded;

        GameAudio.SetMusicDucked(false);
    }

    public void RetreatToMap()
    {
        RetreatToScene(_mapSceneName);
    }

    public void RetreatToMainMenu()
    {
        RetreatToScene(_menuSceneName);
    }

    public string BuildRetreatRewardText()
    {
        if (_runEnded && _rewardApplied)
            return "Награда за забег уже начислена.";

        bool victory = _runEnded;
        RunReward reward = CalculateReward(victory);
        string text = "Убийства: " + reward.Kills + " × " + _rewardSettings.ExperiencePerKill
                      + " = +" + reward.ExperienceForKills + "\n"
                      + "Элиты: " + reward.EliteKills + " × " + _rewardSettings.ExperiencePerElite
                      + " = +" + reward.ExperienceForElites + "\n"
                      + "Пройдено волн: " + reward.CompletedWaves + " × " + _rewardSettings.ExperiencePerWave
                      + " = +" + reward.ExperienceForWaves + "\n";

        if (reward.VictoryExperience > 0)
            text += "Бонус за победу: +" + reward.VictoryExperience + "\n";

        MetaProgression progression = MetaProgression.Instance;
        int total = progression != null
            ? progression.CalculateExperienceGain(reward.TotalExperience)
            : reward.TotalExperience;

        if (total != reward.TotalExperience)
            text += "С бонусом опыта за забег: +" + total + "\n";

        return text + "Итого: +" + total + " опыта и бонусов";
    }

    private static void LoadScene(string sceneName)
    {
        Time.timeScale = NormalTimeScale;
        SceneManager.LoadScene(sceneName);
    }

    private void RetreatToScene(string sceneName)
    {
        if (_rewardApplied == false)
        {
            bool victory = _runEnded;
            _runEnded = true;
            _level = ResolveLevel();
            _victorySequenceActive = false;
            _resultsDelayActive = false;
            _partPickup = null;

            if (_upgradeSelection != null)
                _upgradeSelection.Hide();

            RunReward reward = CalculateReward(victory);
            MetaProgression progression = MetaProgression.Instance;
            ApplyReward(progression, victory, reward);
            _rewardApplied = true;
        }

        LoadScene(sceneName);
    }

    private void HandleRunEnded(bool victory)
    {
        if (_runEnded)
            return;

        _runEnded = true;
        _level = ResolveLevel();

        if (_upgradeSelection != null)
            _upgradeSelection.Hide();

        if (victory)
        {
            BeginVictorySequence();
            return;
        }

        RunReward reward = CalculateReward(false);
        MetaProgression progression = MetaProgression.Instance;
        ApplyReward(progression, false, reward);
        _rewardApplied = true;
        PauseGame();
        ShowResults(false, reward, progression, false);
    }

    private void BeginVictorySequence()
    {
        if (_player != null)
            _player.SetControlEnabled(false);

        MetaProgression progression = MetaProgression.Instance;
        bool partExpected = progression == null || progression.IsLevelCompleted(_level) == false;

        if (_victoryBanner != null)
            _victoryBanner.Show(_level, partExpected);

        _partPickup = null;

        if (partExpected)
        {
            Vector3 dropPosition = _waves != null ? _waves.BossDeathPosition : transform.position;
            _partPickup = PartPickup.Spawn(dropPosition);
        }

        _victoryTimer = 0f;
        _victorySequenceActive = true;
        _resultsDelayActive = false;
    }

    private void TickVictorySequence()
    {
        _victoryTimer += Time.deltaTime;

        if (_victoryTimer < PickupDelay)
            return;

        _victorySequenceActive = false;
        BeginPickupCollect();
    }

    private void BeginPickupCollect()
    {
        if (_partPickup == null)
        {
            OnPartCollected();
            return;
        }

        Vector3 target = _player != null
            ? _player.transform.position + Vector3.up * CharacterTargetHeight
            : _partPickup.transform.position;

        _partPickup.Collect(target, OnPartCollected);
    }

    private void OnPartCollected()
    {
        _partPickup = null;

        RunReward reward = CalculateReward(true);
        MetaProgression progression = MetaProgression.Instance;
        bool newPart = ApplyReward(progression, true, reward);
        _rewardApplied = true;

        if (_victoryBanner != null && progression != null)
            _victoryBanner.SetPartCollected(progression.CollectedParts, progression.TotalLevels, progression.IsStoryFinished, newPart);

        _pendingReward = reward;
        _pendingVictory = true;
        _pendingNewPart = newPart;
        _resultsTimer = 0f;
        _resultsDelayActive = true;
    }

    private void TickResultsDelay()
    {
        _resultsTimer += Time.deltaTime;

        if (_resultsTimer < ResultsDelay)
            return;

        _resultsDelayActive = false;

        if (_victoryBanner != null)
            _victoryBanner.Hide();

        PauseGame();
        ShowResults(_pendingVictory, _pendingReward, MetaProgression.Instance, _pendingNewPart);
    }

    private int ResolveLevel()
    {
        return _waves != null
            ? _waves.CurrentLevel
            : StoryModeSession.ClampLevel(StoryModeSession.SelectedLevel);
    }

    private RunReward CalculateReward(bool victory)
    {
        int kills = _waves != null ? _waves.Kills : 0;
        int eliteKills = _waves != null ? _waves.EliteKills : 0;
        int completedWaves = _waves != null ? _waves.CompletedWaves : 0;
        return RunRewardCalculator.Calculate(kills, completedWaves, eliteKills, victory, _rewardSettings);
    }

    private bool ApplyReward(MetaProgression progression, bool victory, RunReward reward)
    {
        if (progression == null)
        {
            Debug.LogError($"[{nameof(RunResultsPresenter)}] {nameof(MetaProgression)} не инициализирована.", this);
            return false;
        }

        progression.AddExperience(reward.TotalExperience);

        if (victory == false)
            return false;

        return progression.CompleteLevel(_level);
    }

    private void PauseGame()
    {
        if (_pause != null)
            _pause.OnSilentPauseNeeded();
        else
            Time.timeScale = PausedTimeScale;

        GameAudio.SetMusicDucked(true);
    }

    private void ShowResults(bool victory, RunReward reward, MetaProgression progression, bool newPart)
    {
        if (_titleLabel != null)
            _titleLabel.text = victory ? "Победа" : "Поражение";

        if (_rewardLabel != null)
            _rewardLabel.text = BuildRewardText(reward);

        if (_progressLabel != null)
            _progressLabel.text = BuildProgressText(progression, victory, newPart);

        if (_panel != null)
        {
            _panel.transform.SetAsLastSibling();
            _panel.SetActive(true);
        }
    }

    private string BuildRewardText(RunReward reward)
    {
        string victoryLine = reward.VictoryExperience > 0 ? "+" + reward.VictoryExperience : "—";

        return "Убийства: " + reward.Kills + " × " + _rewardSettings.ExperiencePerKill
               + " = +" + reward.ExperienceForKills + "\n"
               + "Элиты: " + reward.EliteKills + " × " + _rewardSettings.ExperiencePerElite
               + " = +" + reward.ExperienceForElites + "\n"
               + "Пройдено волн: " + reward.CompletedWaves + " × " + _rewardSettings.ExperiencePerWave
               + " = +" + reward.ExperienceForWaves + "\n"
               + "Бонус за победу: " + victoryLine + "\n"
               + "Итого бонусов: +" + reward.TotalExperience;
    }

    private string BuildProgressText(MetaProgression progression, bool victory, bool newPart)
    {
        if (progression == null)
            return "Мета-прогрессия недоступна";

        int percent = Mathf.RoundToInt(progression.ExperienceProgress * PercentMultiplier);
        string levelLine;

        if (victory == false)
            levelLine = "Уровень " + _level + ": поражение";
        else if (newPart)
            levelLine = "Уровень " + _level + " пройден! Новая запчасть собрана.";
        else
            levelLine = "Уровень " + _level + " пройден повторно.";

        string partsLine = "Запчасти: " + progression.CollectedParts + " / " + progression.TotalLevels;

        if (progression.IsStoryFinished)
            partsLine += " — корабль починен!\nБесконечный режим открыт!";

        return levelLine + "\n"
               + "Мета-уровень: " + progression.MetaLevel + "\n"
               + "Опыт: " + progression.CurrentExperience + " / " + progression.RequiredExperience
               + " (" + percent + "%)\n"
               + partsLine + "\n"
               + "Доступно бонусов: " + progression.AvailableBonuses;
    }

    private void RestartRun()
    {
        StoryModeSession.SelectedLevel = StoryModeSession.ClampLevel(_level);
        LoadScene(_gameSceneName);
    }

    private void OpenLevelMap()
    {
        LoadScene(_mapSceneName);
    }
}
