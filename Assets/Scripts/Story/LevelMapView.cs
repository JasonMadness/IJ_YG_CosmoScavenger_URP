using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LevelMapView : MonoBehaviour
{
    private const int Columns = 10;
    private const float Half = 0.5f;
    private const float NodeWidth = 148f;
    private const float NodeHeight = 104f;
    private const float NodeSpacingX = 24f;
    private const float NodeSpacingY = 28f;
    private const float GridCenterOffsetY = -30f;
    private const int LevelFontSize = 34;
    private const int SubLabelFontSize = 16;
    private const int TitleFontSize = 54;
    private const int PartsFontSize = 30;
    private const int FooterFontSize = 26;
    private const int BackButtonFontSize = 30;
    private const int BackButtonWidth = 220;
    private const int BackButtonHeight = 64;
    private const float TitleTopOffset = -36f;
    private const float PartsTopOffset = -112f;
    private const float HeaderLeftOffset = 60f;
    private const float FooterBottomOffset = 34f;
    private const float MuteIndicatorTopOffset = -116f;
    private const float MuteIndicatorWidth = 440f;
    private const float MuteIndicatorHeight = 60f;
    private const int MuteIndicatorFontSize = 24;
    private const float HeaderWidth = 1200f;
    private const float TitleHeight = 70f;
    private const float PartsHeight = 54f;
    private const float FooterHeight = 50f;
    private const float FooterWidth = 1400f;
    private const float NormalTimeScale = 1f;

    private static readonly Color BackgroundColor = new Color(0.03f, 0.045f, 0.09f, 1f);
    private static readonly Color CompletedColor = new Color(0.11f, 0.48f, 0.42f, 1f);
    private static readonly Color AvailableColor = new Color(0.85f, 0.55f, 0.12f, 1f);
    private static readonly Color LockedColor = new Color(0.15f, 0.16f, 0.21f, 0.85f);
    private static readonly Color WhiteColor = new Color(1f, 1f, 1f, 1f);
    private static readonly Color LockedTextColor = new Color(0.52f, 0.55f, 0.62f, 1f);
    private static readonly Color PartsColor = new Color(1f, 0.82f, 0.38f, 1f);
    private static readonly Color FooterColor = new Color(0.7f, 0.78f, 0.9f, 1f);
    private static readonly Color BackButtonColor = new Color(0.16f, 0.24f, 0.42f, 1f);
    private static readonly Color MuteIndicatorColor = new Color(0.62f, 0.28f, 0.18f, 1f);

    [SerializeField] private Font _font;
    [SerializeField] private string _gameSceneName = "GameScene";
    [SerializeField] private string _menuSceneName = "MenuScene";

    private readonly Image[] _nodeImages = new Image[StoryModeSession.TotalLevels];
    private readonly Button[] _nodeButtons = new Button[StoryModeSession.TotalLevels];
    private readonly Text[] _nodeLabels = new Text[StoryModeSession.TotalLevels];

    private Text _partsLabel;
    private Text _footerLabel;
    private MetaProgression _progression;

    private void Awake()
    {
        BuildLayout();
    }

    private void OnEnable()
    {
        _progression = MetaProgression.Instance;

        if (_progression != null)
            _progression.Changed += Refresh;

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

    private static Image CreateImage(Transform parent, string objectName, Color color)
    {
        RectTransform rect = CreateRect(parent, objectName);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    private static Button CreateButton(Transform parent, string objectName, Color color)
    {
        Image image = CreateImage(parent, objectName, color);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        return button;
    }

    private static RectTransform CreateRect(Transform parent, string objectName)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform));
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        return rect;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void BuildLayout()
    {
        RectTransform root = (RectTransform)transform;

        Image background = CreateImage(root, "Background", BackgroundColor);
        Stretch(background.rectTransform);

        Text title = CreateText(root, "Title", "Карта уровней", TitleFontSize, FontStyle.Bold, TextAnchor.MiddleLeft, WhiteColor);
        RectTransform titleRect = title.rectTransform;
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(0f, 1f);
        titleRect.pivot = new Vector2(0f, 1f);
        titleRect.anchoredPosition = new Vector2(HeaderLeftOffset, TitleTopOffset);
        titleRect.sizeDelta = new Vector2(HeaderWidth, TitleHeight);

        _partsLabel = CreateText(root, "PartsLabel", string.Empty, PartsFontSize, FontStyle.Normal, TextAnchor.MiddleLeft, PartsColor);
        RectTransform partsRect = _partsLabel.rectTransform;
        partsRect.anchorMin = new Vector2(0f, 1f);
        partsRect.anchorMax = new Vector2(0f, 1f);
        partsRect.pivot = new Vector2(0f, 1f);
        partsRect.anchoredPosition = new Vector2(HeaderLeftOffset, PartsTopOffset);
        partsRect.sizeDelta = new Vector2(HeaderWidth, PartsHeight);

        BuildLevelGrid(root);

        Button backButton = CreateButton(root, "BackButton", BackButtonColor);
        RectTransform backRect = backButton.GetComponent<RectTransform>();
        backRect.anchorMin = new Vector2(1f, 1f);
        backRect.anchorMax = new Vector2(1f, 1f);
        backRect.pivot = new Vector2(1f, 1f);
        backRect.anchoredPosition = new Vector2(-HeaderLeftOffset, TitleTopOffset);
        backRect.sizeDelta = new Vector2(BackButtonWidth, BackButtonHeight);
        backButton.onClick.AddListener(ReturnToMenu);
        Text backLabel = CreateText(backRect, "Label", "Назад", BackButtonFontSize, FontStyle.Bold, TextAnchor.MiddleCenter, WhiteColor);
        Stretch(backLabel.rectTransform);

        BuildMuteIndicator(root);

        _footerLabel = CreateText(root, "FooterLabel", string.Empty, FooterFontSize, FontStyle.Normal, TextAnchor.MiddleCenter, FooterColor);
        RectTransform footerRect = _footerLabel.rectTransform;
        footerRect.anchorMin = new Vector2(Half, 0f);
        footerRect.anchorMax = new Vector2(Half, 0f);
        footerRect.pivot = new Vector2(Half, 0f);
        footerRect.anchoredPosition = new Vector2(0f, FooterBottomOffset);
        footerRect.sizeDelta = new Vector2(FooterWidth, FooterHeight);
    }

    private void BuildMuteIndicator(RectTransform root)
    {
        Button muteIndicator = CreateButton(root, "MuteIndicator", MuteIndicatorColor);
        RectTransform rect = muteIndicator.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-HeaderLeftOffset, MuteIndicatorTopOffset);
        rect.sizeDelta = new Vector2(MuteIndicatorWidth, MuteIndicatorHeight);

        Text label = CreateText(rect, "Label", "Звук выключен — нажмите, чтобы включить", MuteIndicatorFontSize, FontStyle.Bold, TextAnchor.MiddleCenter, WhiteColor);
        Stretch(label.rectTransform);

        MuteIndicatorView indicatorView = gameObject.AddComponent<MuteIndicatorView>();
        indicatorView.Bind(muteIndicator);
    }

    private void BuildLevelGrid(RectTransform root)
    {
        int rows = Mathf.CeilToInt((float)StoryModeSession.TotalLevels / Columns);
        float gridWidth = Columns * NodeWidth + (Columns - 1) * NodeSpacingX;
        float gridHeight = rows * NodeHeight + (rows - 1) * NodeSpacingY;

        for (int level = StoryModeSession.FirstLevel; level <= StoryModeSession.TotalLevels; level++)
        {
            int index = level - StoryModeSession.FirstLevel;
            int column = index % Columns;
            int row = index / Columns;
            float x = column * (NodeWidth + NodeSpacingX) - gridWidth * Half + NodeWidth * Half;
            float y = gridHeight * Half - NodeHeight * Half - row * (NodeHeight + NodeSpacingY) + GridCenterOffsetY;

            Image image = CreateNodeImage(root, level, new Vector2(x, y));
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            int capturedLevel = level;
            button.onClick.AddListener(() => SelectLevel(capturedLevel));

            Text label = CreateText(image.rectTransform, "Label", string.Empty, LevelFontSize, FontStyle.Bold, TextAnchor.MiddleCenter, WhiteColor);
            label.supportRichText = true;
            Stretch(label.rectTransform);

            _nodeImages[index] = image;
            _nodeButtons[index] = button;
            _nodeLabels[index] = label;
        }
    }

    private Image CreateNodeImage(RectTransform root, int level, Vector2 position)
    {
        Image image = CreateImage(root, "Level" + level, LockedColor);
        RectTransform rect = image.rectTransform;
        rect.anchorMin = new Vector2(Half, Half);
        rect.anchorMax = new Vector2(Half, Half);
        rect.pivot = new Vector2(Half, Half);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(NodeWidth, NodeHeight);
        return image;
    }

    private Text CreateText(
        Transform parent,
        string objectName,
        string content,
        int fontSize,
        FontStyle fontStyle,
        TextAnchor alignment,
        Color color)
    {
        RectTransform rect = CreateRect(parent, objectName);
        Text text = rect.gameObject.AddComponent<Text>();
        text.font = ResolveFont();
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.alignment = alignment;
        text.color = color;
        text.text = content;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private Font ResolveFont()
    {
        if (_font != null)
            return _font;

        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    private void Refresh()
    {
        if (_progression == null)
            _progression = MetaProgression.Instance;

        if (_progression == null)
            return;

        if (_partsLabel != null)
        {
            _partsLabel.text = _progression.IsStoryFinished
                ? "Запчасти: " + _progression.CollectedParts + " / " + _progression.TotalLevels + " — корабль починен!"
                : "Запчасти: " + _progression.CollectedParts + " / " + _progression.TotalLevels;
        }

        if (_footerLabel != null)
        {
            _footerLabel.text = _progression.IsStoryFinished
                ? "Сюжет пройден! Бесконечный режим открыт. Уровни доступны для повторного прохождения."
                : "Выберите доступный уровень. Пройденные уровни можно переигрывать.";
        }

        for (int level = StoryModeSession.FirstLevel; level <= StoryModeSession.TotalLevels; level++)
        {
            int index = level - StoryModeSession.FirstLevel;
            bool completed = _progression.IsLevelCompleted(level);
            bool unlocked = _progression.IsLevelUnlocked(level);

            if (_nodeImages[index] != null)
                _nodeImages[index].color = ResolveNodeColor(completed, unlocked);

            if (_nodeButtons[index] != null)
                _nodeButtons[index].interactable = unlocked;

            if (_nodeLabels[index] != null)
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
