using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MainMenuPresenter : MonoBehaviour
{
    [SerializeField] private string _mapSceneName = "LevelMapScene";
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _shopButton;
    [SerializeField] private Button _resetProgressButton;
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private TMP_Text _levelLabel;
    [SerializeField] private TMP_Text _storyLabel;
    [SerializeField] private MainMenuSettingsView _settingsView;

    private MetaProgression _progression;

    private void OnEnable()
    {
        _startButton.onClick.AddListener(OpenLevelMap);
        _shopButton.onClick.AddListener(OpenShop);

        if (_resetProgressButton != null)
            _resetProgressButton.onClick.AddListener(ResetProgress);

        _progression = MetaProgression.Instance;

        if (_progression != null)
            _progression.Changed += Refresh;

        Refresh();
    }

    private void Update()
    {
        if (Keyboard.current == null || Keyboard.current.escapeKey.wasPressedThisFrame == false)
            return;

        if (_settingsView != null && _settingsView.IsOpen)
        {
            _settingsView.Close();
            return;
        }

        GameAudio.ToggleUserMute();
    }

    private void OnDisable()
    {
        _startButton.onClick.RemoveListener(OpenLevelMap);
        _shopButton.onClick.RemoveListener(OpenShop);

        if (_resetProgressButton != null)
            _resetProgressButton.onClick.RemoveListener(ResetProgress);

        if (_progression != null)
            _progression.Changed -= Refresh;
    }

    private void OpenLevelMap()
    {
        SceneManager.LoadScene(_mapSceneName);
    }

    private void OpenShop()
    {
        if (_shopPanel != null)
            _shopPanel.SetActive(true);
    }

    private void ResetProgress()
    {
        if (_progression == null)
            return;

        StoryModeSession.SelectedLevel = StoryModeSession.FirstLevel;
        _progression.ResetToBase();
        Refresh();
    }

    private void Refresh()
    {
        if (_progression == null)
            return;

        _levelLabel.text = $"Уровень: {_progression.MetaLevel}";

        if (_progression.IsStoryFinished)
            _storyLabel.text = $"Запчасти: {_progression.CollectedParts} / {_progression.TotalLevels} — корабль починен! Бесконечный режим открыт!";
        else
            _storyLabel.text = $"Запчасти: {_progression.CollectedParts} / {_progression.TotalLevels}";
    }
}
