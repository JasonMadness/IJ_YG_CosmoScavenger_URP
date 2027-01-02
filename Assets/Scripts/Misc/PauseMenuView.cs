using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UiFactory;

public sealed class PauseMenuView : MonoBehaviour
{
    private const float PausedTimeScale = 0f;
    private const float NormalTimeScale = 1f;
    private const float Half = 0.5f;
    private const int VolumeSteps = 10;
    private const float PercentMultiplier = 100f;
    private const float CardWidth = 1080f;
    private const float CardHeight = 920f;
    private const float CardPixelsPerUnitMultiplier = 2.5f;
    private const float TitlePlateWidth = 480f;
    private const float TitlePlateHeight = 68f;
    private const float TitlePlateTop = 14f;
    private const float TitlePixelsPerUnitMultiplier = 2f;
    private const float SliderPixelsPerUnitMultiplier = 1f;
    private const float TitleWidth = 960f;
    private const float TitleHeight = 64f;
    private const float TitleTop = 18f;
    private const float LevelTop = 82f;
    private const float LevelHeight = 38f;
    private const float StatsTop = 122f;
    private const float StatsWidth = 960f;
    private const float StatsHeight = 210f;
    private const float RewardTitleTop = 338f;
    private const float RewardTitleWidth = 960f;
    private const float RewardTitleHeight = 36f;
    private const float RewardTop = 376f;
    private const float RewardWidth = 960f;
    private const float RewardHeight = 220f;
    private const float WarningTop = 602f;
    private const float WarningWidth = 980f;
    private const float WarningHeight = 42f;
    private const float VolumeLabelTop = 648f;
    private const float VolumeLabelWidth = 760f;
    private const float VolumeLabelHeight = 32f;
    private const float VolumeSliderTop = 682f;
    private const float VolumeSliderWidth = 620f;
    private const float VolumeSliderHeight = 28f;
    private const float EffectsVolumeLabelTop = 720f;
    private const float EffectsVolumeSliderTop = 754f;
    private const float VolumeHandleWidth = 44f;
    private const float ButtonTop = 798f;
    private const float ButtonWidth = 320f;
    private const float ButtonHeight = 78f;
    private const float ButtonSpacing = 24f;
    private const float ButtonStep = ButtonWidth + ButtonSpacing;
    private const float ButtonPixelsPerUnitMultiplier = 1.15f;
    private const float ButtonTextPaddingHorizontal = 20f;
    private const float ButtonTextPaddingVertical = 8f;
    private const float RewardLineSpacing = 1.12f;
    private const int TitleFontSize = 54;
    private const int LevelFontSize = 28;
    private const int StatsFontSize = 26;
    private const int RewardTitleFontSize = 28;
    private const int RewardFontSize = 25;
    private const int WarningFontSize = 20;
    private const int VolumeFontSize = 24;
    private const int ButtonFontSize = 28;
    private const int SecondsPerMinute = 60;
    private const float BuildWidth = 390f;
    private const float BuildGap = 16f;
    private const float CardOffset = -(BuildWidth + BuildGap) * Half;
    private const float BuildOffset = CardOffset + (CardWidth + BuildWidth) * Half + BuildGap;
    private const float BuildTextWidth = 376f;
    private const float BuildTitleHeight = 40f;
    private const float WeaponTitleTop = 40f;
    private const float WeaponTop = 88f;
    private const float WeaponHeight = 180f;
    private const float UpgradesTitleTop = 292f;
    private const float UpgradesTop = 340f;
    private const float UpgradesHeight = 540f;
    private const int BuildFontSize = 20;
    private const int BuildMinFontSize = 14;

    private const string ContinueLabel = "Продолжить";
    private const string RetreatLabel = "Отступить";
    private const string ConfirmRetreatLabel = "Вы уверены?";
    private const string MenuLabel = "В главное меню";
    private const string TimeFormat = "00";

    private static readonly Color OverlayColor = new Color(0.01f, 0.015f, 0.03f, 0.78f);
    private static readonly Color CardColor = new Color(0f, 0.5490196f, 1f, 0.95f);
    private static readonly Color TitlePlateColor = new Color(0f, 0.5490196f, 1f, 1f);
    private static readonly Color TitleColor = new Color(1f, 1f, 1f, 1f);
    private static readonly Color LevelColor = new Color(1f, 0.82f, 0.38f, 1f);
    private static readonly Color StatsColor = new Color(0.9f, 0.95f, 1f, 1f);
    private static readonly Color RewardTitleColor = new Color(1f, 0.82f, 0.38f, 1f);
    private static readonly Color RewardColor = new Color(0.9f, 0.94f, 1f, 1f);
    private static readonly Color WarningColor = new Color(1f, 0.86f, 0.72f, 1f);
    private static readonly Color VolumeColor = new Color(0.82f, 0.88f, 0.96f, 1f);
    private static readonly Color SliderBackgroundColor = new Color(0f, 0.5490196f, 1f, 1f);
    private static readonly Color SliderFillColor = new Color(0.4f, 0.85f, 1f, 1f);
    private static readonly Color SliderHandleColor = new Color(1f, 1f, 1f, 1f);
    private static readonly Color ContinueColor = new Color(0f, 0.5490196f, 1f, 1f);
    private static readonly Color RetreatColor = new Color(1f, 0.32f, 0.32f, 1f);
    private static readonly Color ConfirmRetreatColor = new Color(0.9f, 0.18f, 0.18f, 1f);
    private static readonly Color MenuColor = new Color(1f, 0.68f, 0.16f, 1f);
    private static readonly Color ButtonTextColor = new Color(1f, 1f, 1f, 1f);

    [SerializeField] private Pause _pause;
    [SerializeField] private Waves _waves;
    [SerializeField] private Player _player;
    [SerializeField] private RunResultsPresenter _runResults;
    [SerializeField] private TMP_FontAsset _fontAsset;
    [SerializeField] private Sprite _panelSprite;
    [SerializeField] private Sprite _windowSprite;
    [SerializeField] private Sprite _titleSprite;
    [SerializeField] private Sprite _buttonSprite;

    private GameObject _panel;
    private TMP_Text _levelLabel;
    private TMP_Text _statsLabel;
    private TMP_Text _weaponLabel;
    private TMP_Text _upgradesLabel;
    private TMP_Text _rewardTitleLabel;
    private TMP_Text _rewardLabel;
    private TMP_Text _warningLabel;
    private TMP_Text _musicVolumeLabel;
    private Slider _musicVolumeSlider;
    private TMP_Text _effectsVolumeLabel;
    private Slider _effectsVolumeSlider;
    private Button _continueButton;
    private Button _retreatButton;
    private TMP_Text _retreatLabel;
    private Button _menuButton;
    private bool _isOpen;
    private bool _retreatConfirmed;

    private void Awake()
    {
        BuildLayout();
        _continueButton.onClick.AddListener(Resume);
        _retreatButton.onClick.AddListener(HandleRetreatClicked);
        _menuButton.onClick.AddListener(HandleMainMenuClicked);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null || keyboard.escapeKey.wasPressedThisFrame == false)
            return;

        if (_isOpen)
        {
            Resume();
            return;
        }

        if (CanOpen())
            Open();
    }

    private static string FormatRunTime(float seconds)
    {
        int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(seconds));
        int minutes = totalSeconds / SecondsPerMinute;
        int remainingSeconds = totalSeconds % SecondsPerMinute;
        return minutes.ToString(TimeFormat) + ":" + remainingSeconds.ToString(TimeFormat);
    }

    private static void PlaceTop(RectTransform rect, float top, float width, float height, float xOffset = 0f)
    {
        Place(rect, new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector2(xOffset, -top), new Vector2(width, height));
    }

    private void BuildLayout()
    {
        RectTransform root = (RectTransform)transform;

        Image overlay = CreateImage(root, "PausePanel", OverlayColor, true);
        Stretch(overlay.rectTransform);
        _panel = overlay.gameObject;

        Image card = CreateImage(overlay.transform, "Card", CardColor, true);
        ApplySprite(card, _windowSprite, CardPixelsPerUnitMultiplier);
        RectTransform cardRect = card.rectTransform;
        Place(cardRect, new Vector2(Half, Half), new Vector2(Half, Half), new Vector2(CardOffset, 0f), new Vector2(CardWidth, CardHeight));

        BuildSummaryPanel(overlay.transform);

        Image titlePlate = CreateImage(cardRect, "TitlePlate", TitlePlateColor);
        ApplySprite(titlePlate, _titleSprite, TitlePixelsPerUnitMultiplier);
        PlaceTop(titlePlate.rectTransform, TitlePlateTop, TitlePlateWidth, TitlePlateHeight);

        TMP_Text title = CreateText(cardRect, "Title", "Пауза", TitleFontSize, FontStyles.Bold, TextAlignmentOptions.Center, TitleColor);
        PlaceTop(title.rectTransform, TitleTop, TitleWidth, TitleHeight);

        _levelLabel = CreateText(cardRect, "LevelLabel", string.Empty, LevelFontSize, FontStyles.Bold, TextAlignmentOptions.Center, LevelColor);
        PlaceTop(_levelLabel.rectTransform, LevelTop, StatsWidth, LevelHeight);

        _statsLabel = CreateText(cardRect, "StatsLabel", string.Empty, StatsFontSize, FontStyles.Normal, TextAlignmentOptions.Center, StatsColor);
        PlaceTop(_statsLabel.rectTransform, StatsTop, StatsWidth, StatsHeight);

        _rewardTitleLabel = CreateText(cardRect, "RewardTitle", string.Empty, RewardTitleFontSize, FontStyles.Bold, TextAlignmentOptions.Center, RewardTitleColor);
        PlaceTop(_rewardTitleLabel.rectTransform, RewardTitleTop, RewardTitleWidth, RewardTitleHeight);

        _rewardLabel = CreateText(cardRect, "RewardLabel", string.Empty, RewardFontSize, FontStyles.Normal, TextAlignmentOptions.Top, RewardColor);
        _rewardLabel.lineSpacing = RewardLineSpacing;
        PlaceTop(_rewardLabel.rectTransform, RewardTop, RewardWidth, RewardHeight);

        _warningLabel = CreateText(cardRect, "WarningLabel", string.Empty, WarningFontSize, FontStyles.Normal, TextAlignmentOptions.Center, WarningColor);
        PlaceTop(_warningLabel.rectTransform, WarningTop, WarningWidth, WarningHeight);

        _musicVolumeLabel = CreateText(cardRect, "MusicVolumeLabel", string.Empty, VolumeFontSize, FontStyles.Normal, TextAlignmentOptions.Center, VolumeColor);
        PlaceTop(_musicVolumeLabel.rectTransform, VolumeLabelTop, VolumeLabelWidth, VolumeLabelHeight);

        _musicVolumeSlider = CreateSlider(cardRect, "MusicVolumeSlider");
        PlaceTop((RectTransform)_musicVolumeSlider.transform, VolumeSliderTop, VolumeSliderWidth, VolumeSliderHeight);
        _musicVolumeSlider.onValueChanged.AddListener(HandleMusicVolumeChanged);

        _effectsVolumeLabel = CreateText(cardRect, "EffectsVolumeLabel", string.Empty, VolumeFontSize, FontStyles.Normal, TextAlignmentOptions.Center, VolumeColor);
        PlaceTop(_effectsVolumeLabel.rectTransform, EffectsVolumeLabelTop, VolumeLabelWidth, VolumeLabelHeight);

        _effectsVolumeSlider = CreateSlider(cardRect, "EffectsVolumeSlider");
        PlaceTop((RectTransform)_effectsVolumeSlider.transform, EffectsVolumeSliderTop, VolumeSliderWidth, VolumeSliderHeight);
        _effectsVolumeSlider.onValueChanged.AddListener(HandleEffectsVolumeChanged);

        _continueButton = CreateButton(cardRect, "ContinueButton", ContinueColor, ContinueLabel, ButtonFontSize, out _);
        PlaceTop((RectTransform)_continueButton.transform, ButtonTop, ButtonWidth, ButtonHeight, -ButtonStep);

        _retreatButton = CreateButton(cardRect, "RetreatButton", RetreatColor, RetreatLabel, ButtonFontSize, out _retreatLabel);
        PlaceTop((RectTransform)_retreatButton.transform, ButtonTop, ButtonWidth, ButtonHeight);

        _menuButton = CreateButton(cardRect, "MainMenuButton", MenuColor, MenuLabel, ButtonFontSize, out _);
        PlaceTop((RectTransform)_menuButton.transform, ButtonTop, ButtonWidth, ButtonHeight, ButtonStep);

        _panel.SetActive(false);
    }

    private void BuildSummaryPanel(Transform parent)
    {
        Image panel = CreateImage(parent, "BuildPanel", CardColor, true);
        ApplySprite(panel, _windowSprite, CardPixelsPerUnitMultiplier);
        RectTransform panelRect = panel.rectTransform;
        Place(panelRect, new Vector2(Half, Half), new Vector2(Half, Half), new Vector2(BuildOffset, 0f), new Vector2(BuildWidth, CardHeight));

        TMP_Text weaponTitle = CreateText(panelRect, "WeaponTitle", "Оружие", RewardTitleFontSize, FontStyles.Bold, TextAlignmentOptions.Center, RewardTitleColor);
        PlaceTop(weaponTitle.rectTransform, WeaponTitleTop, BuildTextWidth, BuildTitleHeight);

        _weaponLabel = CreateText(panelRect, "WeaponLabel", string.Empty, BuildFontSize, FontStyles.Normal, TextAlignmentOptions.Top, StatsColor);
        PlaceTop(_weaponLabel.rectTransform, WeaponTop, BuildTextWidth, WeaponHeight);

        TMP_Text upgradesTitle = CreateText(panelRect, "UpgradesTitle", "Апгрейды", RewardTitleFontSize, FontStyles.Bold, TextAlignmentOptions.Center, RewardTitleColor);
        PlaceTop(upgradesTitle.rectTransform, UpgradesTitleTop, BuildTextWidth, BuildTitleHeight);

        _upgradesLabel = CreateText(panelRect, "UpgradesLabel", string.Empty, BuildFontSize, FontStyles.Normal, TextAlignmentOptions.Top, StatsColor);
        _upgradesLabel.enableAutoSizing = true;
        _upgradesLabel.fontSizeMin = BuildMinFontSize;
        _upgradesLabel.fontSizeMax = BuildFontSize;
        _upgradesLabel.overflowMode = TextOverflowModes.Ellipsis;
        PlaceTop(_upgradesLabel.rectTransform, UpgradesTop, BuildTextWidth, UpgradesHeight);
    }

    private void RefreshBuildSummary()
    {
        if (_player == null)
            return;

        _weaponLabel.text = BuildSummaryFormatter.FormatWeapon(_player);
        _upgradesLabel.text = BuildSummaryFormatter.FormatUpgrades(_player.TakenUpgrades);
    }

    private Button CreateButton(Transform parent, string objectName, Color color, string label, int fontSize, out TMP_Text labelText)
    {
        Image image = CreateImage(parent, objectName, color, true);
        ApplySprite(image, _buttonSprite, ButtonPixelsPerUnitMultiplier);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        labelText = CreateText(image.rectTransform, "Label", label, fontSize, FontStyles.Bold, TextAlignmentOptions.Center, ButtonTextColor);
        Stretch(labelText.rectTransform);
        labelText.margin = new Vector4(ButtonTextPaddingHorizontal, ButtonTextPaddingVertical, ButtonTextPaddingHorizontal, ButtonTextPaddingVertical);
        return button;
    }

    private Slider CreateSlider(Transform parent, string objectName)
    {
        RectTransform root = CreateRect(parent, objectName);
        Slider slider = root.gameObject.AddComponent<Slider>();

        Image background = CreateImage(root, "Background", SliderBackgroundColor, true);
        ApplySprite(background, _panelSprite, SliderPixelsPerUnitMultiplier);
        Stretch(background.rectTransform);

        RectTransform fillArea = CreateRect(root, "Fill Area");
        Stretch(fillArea);

        Image fill = CreateImage(fillArea, "Fill", SliderFillColor, true);
        ApplySprite(fill, _panelSprite, SliderPixelsPerUnitMultiplier);
        RectTransform fillRect = fill.rectTransform;
        Stretch(fillRect);

        RectTransform handleArea = CreateRect(root, "Handle Slide Area");
        handleArea.anchorMin = Vector2.zero;
        handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = new Vector2(VolumeHandleWidth * Half, 0f);
        handleArea.offsetMax = new Vector2(-VolumeHandleWidth * Half, 0f);

        Image handle = CreateImage(handleArea, "Handle", SliderHandleColor, true);
        ApplySprite(handle, _panelSprite, SliderPixelsPerUnitMultiplier);
        RectTransform handleRect = handle.rectTransform;
        handleRect.sizeDelta = new Vector2(VolumeHandleWidth, 0f);

        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = VolumeSteps;
        slider.wholeNumbers = true;
        return slider;
    }

    private TMP_Text CreateText(
        Transform parent,
        string objectName,
        string content,
        int fontSize,
        FontStyles fontStyle,
        TextAlignmentOptions alignment,
        Color color)
    {
        TMP_Text text = CreateLabel(parent, objectName, _fontAsset, fontStyle, alignment);
        text.fontSize = fontSize;
        text.color = color;
        text.text = content;
        text.richText = true;
        text.enableWordWrapping = true;
        return text;
    }

    private bool CanOpen()
    {
        return _panel != null && _isOpen == false;
    }

    private void Open()
    {
        if (CanOpen() == false)
            return;

        ResetRetreatConfirmation();
        RefreshTexts();
        RefreshBuildSummary();
        SyncVolumeUi();
        _isOpen = true;
        _panel.SetActive(true);
        _panel.transform.SetAsLastSibling();

        if (_pause != null)
            _pause.OnPauseNeeded();
        else
        {
            Time.timeScale = PausedTimeScale;
            GameAudio.SetPaused(true);
        }
    }

    private void Resume()
    {
        if (_isOpen == false)
            return;

        _isOpen = false;
        _panel.SetActive(false);
        ResetRetreatConfirmation();

        if (_pause != null)
            _pause.OnResumeNeeded();
        else
        {
            Time.timeScale = NormalTimeScale;
            GameAudio.SetPaused(false);
        }
    }

    private void HandleRetreatClicked()
    {
        if (_isOpen == false)
            return;

        if (_retreatConfirmed == false)
        {
            ConfirmRetreat();
            return;
        }

        if (_runResults == null)
        {
            Debug.LogError($"[{nameof(PauseMenuView)}] {nameof(_runResults)} не назначен в Inspector.", this);
            Resume();
            return;
        }

        CloseForSceneChange();
        _runResults.RetreatToMap();
    }

    private void HandleMainMenuClicked()
    {
        if (_isOpen == false)
            return;

        if (_runResults == null)
        {
            Debug.LogError($"[{nameof(PauseMenuView)}] {nameof(_runResults)} не назначен в Inspector.", this);
            Resume();
            return;
        }

        CloseForSceneChange();
        _runResults.RetreatToMainMenu();
    }

    private void CloseForSceneChange()
    {
        _isOpen = false;
        _panel.SetActive(false);
        ResetRetreatConfirmation();

        if (_pause != null)
            _pause.OnResumeNeeded();
        else
        {
            Time.timeScale = NormalTimeScale;
            GameAudio.SetPaused(false);
        }
    }

    private void ConfirmRetreat()
    {
        _retreatConfirmed = true;

        if (_retreatLabel != null)
            _retreatLabel.text = ConfirmRetreatLabel;

        SetRetreatButtonColor(ConfirmRetreatColor);
    }

    private void ResetRetreatConfirmation()
    {
        _retreatConfirmed = false;

        if (_retreatLabel != null)
            _retreatLabel.text = RetreatLabel;

        SetRetreatButtonColor(RetreatColor);
    }

    private void SetRetreatButtonColor(Color color)
    {
        if (_retreatButton != null && _retreatButton.targetGraphic != null)
            _retreatButton.targetGraphic.color = color;
    }

    private void RefreshTexts()
    {
        if (_waves != null)
        {
            if (_levelLabel != null)
                _levelLabel.text = BuildLevelText();

            if (_statsLabel != null)
            {
                _statsLabel.text = "Время: " + FormatRunTime(_waves.RunTime) + "\n"
                                   + "Убийства: " + _waves.Kills + "\n"
                                   + "Элиты: " + _waves.EliteKills + "\n"
                                   + "Пройдено волн: " + _waves.CompletedWaves + "\n"
                                   + "Нанесено урона: " + Mathf.RoundToInt(_waves.DamageDealt) + "\n"
                                   + "Получено урона: " + Mathf.RoundToInt(_waves.DamageTaken);
            }
        }

        bool runEnded = _runResults != null && _runResults.IsRunEnded;
        bool rewardApplied = _runResults != null && _runResults.IsRewardApplied;

        if (_rewardTitleLabel != null)
        {
            if (rewardApplied)
                _rewardTitleLabel.text = "Забег завершён:";
            else if (runEnded)
                _rewardTitleLabel.text = "Победа уже одержана:";
            else
                _rewardTitleLabel.text = "Награда при выходе из забега:";
        }

        if (_warningLabel != null)
        {
            if (rewardApplied)
                _warningLabel.text = "Возврат на карту или в главное меню не изменит прогресс.";
            else if (runEnded)
                _warningLabel.text = "Награда за победу сохранится при выходе из забега.";
            else
                _warningLabel.text = "Забег завершится. Бонус за победу и запчасть не начисляются.";
        }

        if (_rewardLabel != null)
            _rewardLabel.text = _runResults != null ? _runResults.BuildRetreatRewardText() : "Награда недоступна";
    }

    private string BuildLevelText()
    {
        if (_waves.IsGameOver)
        {
            return _waves.IsVictory
                ? "Уровень " + _waves.CurrentLevel + " · Победа"
                : "Уровень " + _waves.CurrentLevel + " · Поражение";
        }

        if (_waves.Phase == WavePhase.Boss)
            return "Уровень " + _waves.CurrentLevel + " · Босс";

        return "Уровень " + _waves.CurrentLevel + " · Волна " + _waves.CurrentWave;
    }

    private void SyncVolumeUi()
    {
        if (_musicVolumeSlider != null)
            _musicVolumeSlider.SetValueWithoutNotify(Mathf.RoundToInt(GameAudio.MusicVolume * VolumeSteps));

        if (_effectsVolumeSlider != null)
            _effectsVolumeSlider.SetValueWithoutNotify(Mathf.RoundToInt(GameAudio.SfxVolume * VolumeSteps));

        RefreshVolumeLabels();
    }

    private void HandleMusicVolumeChanged(float value)
    {
        int step = Mathf.RoundToInt(value);
        GameAudio.SetMusicVolume((float)step / VolumeSteps);
        RefreshVolumeLabels();
    }

    private void HandleEffectsVolumeChanged(float value)
    {
        int step = Mathf.RoundToInt(value);
        GameAudio.SetSfxVolume((float)step / VolumeSteps);
        RefreshVolumeLabels();
    }

    private void RefreshVolumeLabels()
    {
        if (_musicVolumeLabel != null)
        {
            int percent = Mathf.RoundToInt(GameAudio.MusicVolume * PercentMultiplier);
            _musicVolumeLabel.text = "Громкость музыки: " + percent + "%";
        }

        if (_effectsVolumeLabel != null)
        {
            int percent = Mathf.RoundToInt(GameAudio.SfxVolume * PercentMultiplier);
            _effectsVolumeLabel.text = "Громкость эффектов: " + percent + "%";
        }
    }
}
