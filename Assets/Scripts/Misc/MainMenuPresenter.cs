using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MainMenuPresenter : MonoBehaviour
{
    [SerializeField] private string _gameSceneName = "GameScene";
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _shopButton;
    [SerializeField] private Button _resetProgressButton;
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private Text _levelLabel;
    [SerializeField] private Text _storyLabel;

    private MetaProgression _progression;

    private void OnEnable()
    {
        _startButton.onClick.AddListener(StartGame);
        _shopButton.onClick.AddListener(OpenShop);

        if (_resetProgressButton != null)
            _resetProgressButton.onClick.AddListener(ResetProgress);

        _progression = MetaProgression.Instance;

        if (_progression != null)
            _progression.Changed += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        _startButton.onClick.RemoveListener(StartGame);
        _shopButton.onClick.RemoveListener(OpenShop);

        if (_resetProgressButton != null)
            _resetProgressButton.onClick.RemoveListener(ResetProgress);

        if (_progression != null)
            _progression.Changed -= Refresh;
    }

    private void StartGame()
    {
        SceneManager.LoadScene(_gameSceneName);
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

        _progression.ResetToBase();
        Refresh();
    }

    private void Refresh()
    {
        if (_progression == null)
            return;

        _levelLabel.text = $"Уровень: {_progression.MetaLevel}";
        _storyLabel.text = $"Сюжет: {_progression.StoryLineIndex} / {_progression.StoryLineCount}";
    }
}
