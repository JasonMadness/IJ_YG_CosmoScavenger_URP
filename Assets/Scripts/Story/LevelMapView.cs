using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LevelMapView : MonoBehaviour
{
    private const int SubLabelFontSize = 14;
    private const float NormalTimeScale = 1f;
    private const string PartsPrefix = "Запчасти: ";
    private const string PartsSeparator = " / ";
    private const string PartsStoryFinishedSuffix = " — корабль починен!";
    private const string FooterStoryFinished = "Сюжет пройден! Бесконечный режим открыт. Уровни доступны для повторного прохождения.";
    private const string FooterDefault = "Выберите доступный уровень. Пройденные уровни можно переигрывать.";

    private static readonly Color CompletedColor = new Color(0.11f, 0.48f, 0.42f, 1f);
    private static readonly Color AvailableColor = new Color(0.85f, 0.55f, 0.12f, 1f);
    private static readonly Color LockedColor = new Color(0.15f, 0.16f, 0.21f, 0.85f);
    private static readonly Color WhiteColor = new Color(1f, 1f, 1f, 1f);
    private static readonly Color LockedTextColor = new Color(0.52f, 0.55f, 0.62f, 1f);

    [SerializeField] private Image[] _nodeImages = new Image[StoryModeSession.TotalLevels];
    [SerializeField] private Button[] _nodeButtons = new Button[StoryModeSession.TotalLevels];
    [SerializeField] private TMP_Text[] _nodeLabels = new TMP_Text[StoryModeSession.TotalLevels];

    [SerializeField] private Button _backButton;
    [SerializeField] private TMP_Text _partsLabel;
    [SerializeField] private TMP_Text _footerLabel;
    [SerializeField] private string _gameSceneName = "GameScene";
    [SerializeField] private string _menuSceneName = "MenuScene";

    private UnityAction[] _nodeClickHandlers;
    private MetaProgression _progression;

    private void OnEnable()
    {
        _progression = MetaProgression.Instance;

        if (_progression != null)
            _progression.Changed += Refresh;

        if (_backButton != null)
            _backButton.onClick.AddListener(ReturnToMenu);

        BindNodeButtons();
        Refresh();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            GameAudio.ToggleUserMute();
    }

    private void OnDisable()
    {
        if (_progression != null)
            _progression.Changed -= Refresh;

        if (_backButton != null)
            _backButton.onClick.RemoveListener(ReturnToMenu);

        UnbindNodeButtons();
    }

    private void BindNodeButtons()
    {
        if (_nodeButtons == null)
            return;

        if (_nodeClickHandlers == null)
        {
            _nodeClickHandlers = new UnityAction[_nodeButtons.Length];

            for (int i = 0; i < _nodeClickHandlers.Length; i++)
            {
                int level = i + StoryModeSession.FirstLevel;
                _nodeClickHandlers[i] = () => SelectLevel(level);
            }
        }

        for (int i = 0; i < _nodeButtons.Length && i < _nodeClickHandlers.Length; i++)
        {
            if (_nodeButtons[i] != null)
                _nodeButtons[i].onClick.AddListener(_nodeClickHandlers[i]);
        }
    }

    private void UnbindNodeButtons()
    {
        if (_nodeButtons == null || _nodeClickHandlers == null)
            return;

        for (int i = 0; i < _nodeButtons.Length && i < _nodeClickHandlers.Length; i++)
        {
            if (_nodeButtons[i] != null)
                _nodeButtons[i].onClick.RemoveListener(_nodeClickHandlers[i]);
        }
    }

    private static Color ResolveNodeColor(bool completed, bool unlocked)
    {
        if (completed)
            return CompletedColor;

        return unlocked ? AvailableColor : LockedColor;
    }

    private static string BuildNodeText(int level, bool completed, bool unlocked)
    {
        string status;

        if (completed)
            status = "Пройден";
        else if (unlocked)
            status = "Доступен";
        else
            status = "Закрыт";

        return level + "\n<size=" + SubLabelFontSize + ">" + status + "</size>";
    }

    private static void LoadScene(string sceneName)
    {
        Time.timeScale = NormalTimeScale;
        SceneManager.LoadScene(sceneName);
    }

    private void Refresh()
    {
        if (_progression == null)
            _progression = MetaProgression.Instance;

        if (_progression == null)
            return;

        if (_partsLabel != null)
        {
            _partsLabel.text = PartsPrefix + _progression.CollectedParts + PartsSeparator + _progression.TotalLevels
                               + (_progression.IsStoryFinished ? PartsStoryFinishedSuffix : string.Empty);
        }

        if (_footerLabel != null)
            _footerLabel.text = _progression.IsStoryFinished ? FooterStoryFinished : FooterDefault;

        for (int level = StoryModeSession.FirstLevel; level <= StoryModeSession.TotalLevels; level++)
        {
            int index = level - StoryModeSession.FirstLevel;
            bool completed = _progression.IsLevelCompleted(level);
            bool unlocked = _progression.IsLevelUnlocked(level);

            if (index >= 0 && index < _nodeImages.Length && _nodeImages[index] != null)
                _nodeImages[index].color = ResolveNodeColor(completed, unlocked);

            if (index >= 0 && index < _nodeButtons.Length && _nodeButtons[index] != null)
                _nodeButtons[index].interactable = unlocked;

            if (index >= 0 && index < _nodeLabels.Length && _nodeLabels[index] != null)
            {
                _nodeLabels[index].color = unlocked ? WhiteColor : LockedTextColor;
                _nodeLabels[index].text = BuildNodeText(level, completed, unlocked);
            }
        }
    }

    private void SelectLevel(int level)
    {
        if (_progression != null && _progression.IsLevelUnlocked(level) == false)
            return;

        StoryModeSession.SelectedLevel = StoryModeSession.ClampLevel(level);
        LoadScene(_gameSceneName);
    }

    private void ReturnToMenu()
    {
        LoadScene(_menuSceneName);
    }
}
