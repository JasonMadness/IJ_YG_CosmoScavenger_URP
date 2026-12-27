using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuSettingsView : MonoBehaviour
{
    private const int VolumeSteps = 10;
    private const float PercentMultiplier = 100f;

    [SerializeField] private Button _openButton;
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _musicLabel;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Button _closeButton;

    public bool IsOpen => _panel != null && _panel.activeSelf;

    private void Awake()
    {
        if (_panel != null)
            _panel.SetActive(false);

        if (_openButton != null)
            _openButton.onClick.AddListener(Open);

        if (_musicSlider != null)
        {
            _musicSlider.minValue = 0f;
            _musicSlider.maxValue = VolumeSteps;
            _musicSlider.wholeNumbers = true;
            _musicSlider.onValueChanged.AddListener(HandleMusicVolumeChanged);
        }

        if (_closeButton != null)
            _closeButton.onClick.AddListener(Close);

        ReportMissingReferences();
    }

    private void OnDestroy()
    {
        if (_openButton != null)
            _openButton.onClick.RemoveListener(Open);

        if (_musicSlider != null)
            _musicSlider.onValueChanged.RemoveListener(HandleMusicVolumeChanged);

        if (_closeButton != null)
            _closeButton.onClick.RemoveListener(Close);
    }

    public void Open()
    {
        if (_panel == null)
            return;

        if (_musicSlider != null)
            _musicSlider.SetValueWithoutNotify(Mathf.RoundToInt(GameAudio.MusicVolume * VolumeSteps));

        RefreshMusicLabel();
        _panel.SetActive(true);
        _panel.transform.SetAsLastSibling();
    }

    public void Close()
    {
        if (_panel != null)
            _panel.SetActive(false);
    }

    private void HandleMusicVolumeChanged(float value)
    {
        int step = Mathf.RoundToInt(value);
        GameAudio.SetMusicVolume((float)step / VolumeSteps);
        RefreshMusicLabel();
    }

    private void RefreshMusicLabel()
    {
        if (_musicLabel == null)
            return;

        int percent = Mathf.RoundToInt(GameAudio.MusicVolume * PercentMultiplier);
        _musicLabel.text = "Громкость музыки: " + percent + "%";
    }

    private void ReportMissingReferences()
    {
        if (_openButton == null)
            Debug.LogError($"[{nameof(MainMenuSettingsView)}] {nameof(_openButton)} не назначен в Inspector.", this);

        if (_panel == null)
            Debug.LogError($"[{nameof(MainMenuSettingsView)}] {nameof(_panel)} не назначен в Inspector.", this);

        if (_musicLabel == null)
            Debug.LogError($"[{nameof(MainMenuSettingsView)}] {nameof(_musicLabel)} не назначен в Inspector.", this);

        if (_musicSlider == null)
            Debug.LogError($"[{nameof(MainMenuSettingsView)}] {nameof(_musicSlider)} не назначен в Inspector.", this);

        if (_closeButton == null)
            Debug.LogError($"[{nameof(MainMenuSettingsView)}] {nameof(_closeButton)} не назначен в Inspector.", this);
    }
}
