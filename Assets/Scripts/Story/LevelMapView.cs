using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LevelMapView : MonoBehaviour
{
    private const int LevelsPerBiome = 10;
    private const int Columns = LevelsPerBiome;
    private const int BiomeCount = StoryModeSession.TotalLevels / LevelsPerBiome;
    private const int DisplayIndexOffset = 1;
    private const float Half = 0.5f;
    private const float NormalTimeScale = 1f;
    private const float ButtonFadeDuration = 0.1f;

    private const float NodeWidth = 136f;
    private const float NodeHeight = 92f;
    private const float NodeSpacingX = 18f;
    private const float NodePixelsPerUnitMultiplier = 1.7f;
    private const int LevelFontSize = 30;
    private const int SubLabelFontSize = 14;
    private const float NodeTextPadding = 4f;

    private const float BiomePanelWidth = 1800f;
    private const float BiomePanelHeight = 122f;
    private const float BiomePanelSpacing = 14f;
    private const float BiomePanelPixelsPerUnitMultiplier = 1f;
    private const float BiomePanelAlpha = 0.34f;
    private const float BiomeAccentLeft = 12f;
    private const float BiomeAccentWidth = 8f;
    private const float BiomeAccentVerticalInset = 16f;
    private const float BiomeAccentBarAlpha = 0.9f;
    private const float BiomeAccentPixelsPerUnitMultiplier = 1.5f;
    private const float BiomeLabelLeft = 30f;
    private const float BiomeLabelWidth = 200f;
    private const float BiomeLabelNodesGap = 16f;
    private const float BiomeNodeRowLeftOffset = BiomeLabelLeft + BiomeLabelWidth + BiomeLabelNodesGap;
    private const float BiomeTitleHeight = 40f;
    private const float BiomeTitleOffsetY = 12f;
    private const int BiomeTitleFontSize = 20;
    private const int BiomeTitleMinFontSize = 14;
    private const float BiomeRangeHeight = 24f;
    private const float BiomeRangeOffsetY = -18f;
    private const int BiomeRangeFontSize = 14;
    private const float BiomeTitleWhiteBlend = 0.45f;
    private const float BiomePathAlpha = 0.55f;
    private const float PathHeight = 6f;
    private const float PathPixelsPerUnitMultiplier = 2f;
    private const float MapCenterOffsetY = -45f;

    private const float TitlePlateWidth = 560f;
    private const float TitlePlateHeight = 76f;
    private const float TitleTopOffset = -12f;
    private const float TitlePixelsPerUnitMultiplier = 2f;
    private const int TitleFontSize = 40;
    private const float TitleTextPadding = 48f;
    private const float PartsLeftOffset = 44f;
    private const float PartsTopOffset = -38f;
    private const float PartsWidth = 600f;
    private const float PartsHeight = 52f;
    private const int PartsFontSize = 26;
    private const float BackButtonRightOffset = 60f;
    private const float BackButtonTopOffset = -28f;
    private const float BackButtonWidth = 220f;
    private const float BackButtonHeight = 64f;
    private const float ButtonPixelsPerUnitMultiplier = 1.15f;
    private const int BackButtonFontSize = 28;
    private const float ButtonTextPadding = 12f;
    private const float MuteIndicatorRightOffset = 60f;
    private const float MuteIndicatorTopOffset = -108f;
    private const float MuteIndicatorWidth = 440f;
    private const float MuteIndicatorHeight = 56f;
    private const float MuteIndicatorPixelsPerUnitMultiplier = 1.5f;
    private const int MuteIndicatorFontSize = 20;
    private const float MuteIndicatorTextPadding = 18f;
    private const float FooterBottomOffset = 26f;
    private const float FooterWidth = 1600f;
    private const float FooterHeight = 46f;
    private const int FooterFontSize = 22;

    private const float BackgroundTextureHeight = 1024f;
    private const float BackgroundCropHeight = 720f;
    private const string BiomeFallbackPrefix = "Биом ";
    private const string BiomeRangePrefix = "Уровни ";
    private const string BiomeRangeSeparator = "–";

    private static readonly Color BackgroundColor = new Color(0.03f, 0.045f, 0.09f, 1f);
    private static readonly Color AccentBlueColor = new Color(0f, 0.5490196f, 1f, 1f);
    private static readonly Color CompletedColor = new Color(0.11f, 0.48f, 0.42f, 1f);
    private static readonly Color AvailableColor = new Color(0.85f, 0.55f, 0.12f, 1f);
    private static readonly Color LockedColor = new Color(0.15f, 0.16f, 0.21f, 0.85f);
    private static readonly Color WhiteColor = new Color(1f, 1f, 1f, 1f);
    private static readonly Color LockedTextColor = new Color(0.52f, 0.55f, 0.62f, 1f);
    private static readonly Color PartsColor = new Color(1f, 0.82f, 0.45f, 1f);
    private static readonly Color FooterColor = new Color(0.78f, 0.85f, 0.95f, 1f);
    private static readonly Color MuteIndicatorColor = new Color(1f, 0.68f, 0.16f, 1f);
    private static readonly Color NodeHighlightedColor = new Color(0.92f, 0.96f, 1f, 1f);
    private static readonly Color NodePressedColor = new Color(0.78f, 0.82f, 0.9f, 1f);

    private static readonly string[] BiomeNames =
    {
        "Ржавые пустоши",
        "Кристальный грот",
        "Токсичные топи",
        "Ледяной разлом",
        "Пепельное ядро"
    };

    private static readonly Color[] BiomeAccentColors =
    {
        new Color(1f, 0.48f, 0.15f, 1f),
        new Color(0.15f, 0.8f, 0.95f, 1f),
        new Color(0.45f, 0.85f, 0.25f, 1f),
        new Color(0.55f, 0.62f, 1f, 1f),
        new Color(0.95f, 0.28f, 0.45f, 1f)
    };

    private static readonly Rect BackgroundUvRect = new Rect(
        0f,
        (BackgroundTextureHeight - BackgroundCropHeight) * Half / BackgroundTextureHeight,
        1f,
        BackgroundCropHeight / BackgroundTextureHeight);

    [SerializeField] private TMP_FontAsset _fontAsset;
    [SerializeField] private Texture2D _backgroundTexture;
    [SerializeField] private Sprite _titleSprite;
    [SerializeField] private Sprite _panelSprite;
    [SerializeField] private Sprite _buttonSprite;
    [SerializeField] private string _gameSceneName = "GameScene";
    [SerializeField] private string _menuSceneName = "MenuScene";

    private readonly Image[] _nodeImages = new Image[StoryModeSession.TotalLevels];
    private readonly Button[] _nodeButtons = new Button[StoryModeSession.TotalLevels];
    private readonly TMP_Text[] _nodeLabels = new TMP_Text[StoryModeSession.TotalLevels];

    private TMP_Text _partsLabel;
    private TMP_Text _footerLabel;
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

    private static string ResolveBiomeName(int biomeIndex)
    {
        if (biomeIndex < 0 || biomeIndex >= BiomeNames.Length)
            return BiomeFallbackPrefix + (biomeIndex + DisplayIndexOffset);

        return BiomeNames[biomeIndex];
    }

    private static Color ResolveBiomeAccentColor(int biomeIndex)
    {
        if (biomeIndex < 0 || biomeIndex >= BiomeAccentColors.Length)
            return AccentBlueColor;

        return BiomeAccentColors[biomeIndex];
    }

    private static Color ResolveBiomePanelColor(int biomeIndex)
    {
        Color color = ResolveBiomeAccentColor(biomeIndex);
        color.a = BiomePanelAlpha;
        return color;
    }

    private static Color ResolveBiomeTitleColor(int biomeIndex)
    {
        Color color = Color.Lerp(ResolveBiomeAccentColor(biomeIndex), WhiteColor, BiomeTitleWhiteBlend);
        color.a = WhiteColor.a;
        return color;
    }

    private static Color ResolveBiomeAccentBarColor(int biomeIndex)
    {
        Color color = ResolveBiomeAccentColor(biomeIndex);
        color.a = BiomeAccentBarAlpha;
        return color;
    }

    private static Color ResolveBiomePathColor(int biomeIndex)
    {
        Color color = ResolveBiomeAccentColor(biomeIndex);
        color.a = BiomePathAlpha;
        return color;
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

    private static Image CreateSpriteImage(
        Transform parent,
        string objectName,
        Sprite sprite,
        Color color,
        float pixelsPerUnitMultiplier)
    {
        RectTransform rect = CreateRect(parent, objectName);
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.fillCenter = true;
        image.preserveAspect = false;
        image.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private void BuildLayout()
    {
        RectTransform root = (RectTransform)transform;

        BuildBackground(root);
        BuildHeader(root);
        BuildBiomeMap(root);
        BuildMuteIndicator(root);
        BuildFooter(root);
    }

    private void BuildBackground(RectTransform root)
    {
        RectTransform rect = CreateRect(root, "Background");
        Stretch(rect);

        if (_backgroundTexture != null)
        {
            RawImage background = rect.gameObject.AddComponent<RawImage>();
            background.texture = _backgroundTexture;
            background.color = WhiteColor;
            background.uvRect = BackgroundUvRect;
            background.raycastTarget = false;
            return;
        }

        Image fallback = rect.gameObject.AddComponent<Image>();
        fallback.color = BackgroundColor;
        fallback.raycastTarget = false;
    }

    private void BuildHeader(RectTransform root)
    {
        Image titlePlate = CreateSpriteImage(root, "TitlePlate", _titleSprite, AccentBlueColor, TitlePixelsPerUnitMultiplier);
        RectTransform plateRect = titlePlate.rectTransform;
        plateRect.anchorMin = new Vector2(Half, 1f);
        plateRect.anchorMax = new Vector2(Half, 1f);
        plateRect.pivot = new Vector2(Half, 1f);
        plateRect.anchoredPosition = new Vector2(0f, TitleTopOffset);
        plateRect.sizeDelta = new Vector2(TitlePlateWidth, TitlePlateHeight);

        TMP_Text title = CreateText(
            plateRect,
            "Title",
            "Карта уровней",
            TitleFontSize,
            FontStyles.Bold,
            TextAlignmentOptions.Center,
            WhiteColor);
        title.margin = new Vector4(TitleTextPadding, 0f, TitleTextPadding, 0f);
        Stretch(title.rectTransform);

        _partsLabel = CreateText(
            root,
            "PartsLabel",
            string.Empty,
            PartsFontSize,
            FontStyles.Bold,
            TextAlignmentOptions.Left,
            PartsColor);
        RectTransform partsRect = _partsLabel.rectTransform;
        partsRect.anchorMin = new Vector2(0f, 1f);
        partsRect.anchorMax = new Vector2(0f, 1f);
        partsRect.pivot = new Vector2(0f, 1f);
        partsRect.anchoredPosition = new Vector2(PartsLeftOffset, PartsTopOffset);
        partsRect.sizeDelta = new Vector2(PartsWidth, PartsHeight);

        Button backButton = CreateButton(root, "BackButton", AccentBlueColor, ButtonPixelsPerUnitMultiplier);
        RectTransform backRect = backButton.GetComponent<RectTransform>();
        backRect.anchorMin = new Vector2(1f, 1f);
        backRect.anchorMax = new Vector2(1f, 1f);
        backRect.pivot = new Vector2(1f, 1f);
        backRect.anchoredPosition = new Vector2(-BackButtonRightOffset, BackButtonTopOffset);
        backRect.sizeDelta = new Vector2(BackButtonWidth, BackButtonHeight);
        backButton.onClick.AddListener(ReturnToMenu);

        TMP_Text backLabel = CreateText(
            backRect,
            "Label",
            "Назад",
            BackButtonFontSize,
            FontStyles.Bold,
            TextAlignmentOptions.Center,
            WhiteColor);
        backLabel.margin = new Vector4(ButtonTextPadding, 0f, ButtonTextPadding, 0f);
        Stretch(backLabel.rectTransform);
    }

    private void BuildBiomeMap(RectTransform root)
    {
        float totalHeight = BiomeCount * BiomePanelHeight + (BiomeCount - 1) * BiomePanelSpacing;

        for (int biomeIndex = 0; biomeIndex < BiomeCount; biomeIndex++)
        {
            float positionY = totalHeight * Half
                              - BiomePanelHeight * Half
                              - biomeIndex * (BiomePanelHeight + BiomePanelSpacing)
                              + MapCenterOffsetY;
            BuildBiomeBand(root, biomeIndex, positionY);
        }
    }

    private void BuildBiomeBand(RectTransform root, int biomeIndex, float positionY)
    {
        Image band = CreateSpriteImage(
            root,
            "Biome" + (biomeIndex + DisplayIndexOffset),
            _panelSprite,
            ResolveBiomePanelColor(biomeIndex),
            BiomePanelPixelsPerUnitMultiplier);
        RectTransform bandRect = band.rectTransform;
        bandRect.anchorMin = new Vector2(Half, Half);
        bandRect.anchorMax = new Vector2(Half, Half);
        bandRect.pivot = new Vector2(Half, Half);
        bandRect.anchoredPosition = new Vector2(0f, positionY);
        bandRect.sizeDelta = new Vector2(BiomePanelWidth, BiomePanelHeight);

        BuildBiomeAccent(bandRect, biomeIndex);
        BuildBiomeLabel(bandRect, biomeIndex);
        BuildBiomePath(bandRect, biomeIndex);
        BuildBiomeLevels(bandRect, biomeIndex);
    }

    private void BuildBiomeAccent(RectTransform band, int biomeIndex)
    {
        Image accent = CreateSpriteImage(
            band,
            "Accent",
            _panelSprite,
            ResolveBiomeAccentBarColor(biomeIndex),
            BiomeAccentPixelsPerUnitMultiplier);
        RectTransform rect = accent.rectTransform;
        rect.anchorMin = new Vector2(0f, Half);
        rect.anchorMax = new Vector2(0f, Half);
        rect.pivot = new Vector2(0f, Half);
        rect.anchoredPosition = new Vector2(BiomeAccentLeft, 0f);
        rect.sizeDelta = new Vector2(BiomeAccentWidth, BiomePanelHeight - BiomeAccentVerticalInset * 2f);
    }

    private void BuildBiomeLabel(RectTransform band, int biomeIndex)
    {
        TMP_Text title = CreateText(
            band,
            "BiomeTitle",
            ResolveBiomeName(biomeIndex),
            BiomeTitleFontSize,
            FontStyles.Bold,
            TextAlignmentOptions.Left,
            ResolveBiomeTitleColor(biomeIndex));
        RectTransform titleRect = title.rectTransform;
        titleRect.anchorMin = new Vector2(0f, Half);
        titleRect.anchorMax = new Vector2(0f, Half);
        titleRect.pivot = new Vector2(0f, Half);
        titleRect.anchoredPosition = new Vector2(BiomeLabelLeft, BiomeTitleOffsetY);
        titleRect.sizeDelta = new Vector2(BiomeLabelWidth, BiomeTitleHeight);
        title.enableAutoSizing = true;
        title.fontSizeMin = BiomeTitleMinFontSize;
        title.fontSizeMax = BiomeTitleFontSize;

        int firstLevel = biomeIndex * LevelsPerBiome + StoryModeSession.FirstLevel;
        int lastLevel = firstLevel + LevelsPerBiome - DisplayIndexOffset;
        string rangeText = BiomeRangePrefix + firstLevel + BiomeRangeSeparator + lastLevel;

        TMP_Text range = CreateText(
            band,
            "BiomeRange",
            rangeText,
            BiomeRangeFontSize,
            FontStyles.Normal,
            TextAlignmentOptions.Left,
            FooterColor);
        RectTransform rangeRect = range.rectTransform;
        rangeRect.anchorMin = new Vector2(0f, Half);
        rangeRect.anchorMax = new Vector2(0f, Half);
        rangeRect.pivot = new Vector2(0f, Half);
        rangeRect.anchoredPosition = new Vector2(BiomeLabelLeft, BiomeRangeOffsetY);
        rangeRect.sizeDelta = new Vector2(BiomeLabelWidth, BiomeRangeHeight);
    }

    private void BuildBiomePath(RectTransform band, int biomeIndex)
    {
        float nodeRowWidth = Columns * NodeWidth + (Columns - 1) * NodeSpacingX;
        float nodeRowStartX = -BiomePanelWidth * Half + BiomeNodeRowLeftOffset;
        float pathCenterX = nodeRowStartX + nodeRowWidth * Half;

        Image path = CreateSpriteImage(
            band,
            "Path",
            _panelSprite,
            ResolveBiomePathColor(biomeIndex),
            PathPixelsPerUnitMultiplier);
        RectTransform rect = path.rectTransform;
        rect.anchorMin = new Vector2(Half, Half);
        rect.anchorMax = new Vector2(Half, Half);
        rect.pivot = new Vector2(Half, Half);
        rect.anchoredPosition = new Vector2(pathCenterX, 0f);
        rect.sizeDelta = new Vector2(nodeRowWidth - NodeWidth, PathHeight);
    }

    private void BuildBiomeLevels(RectTransform band, int biomeIndex)
    {
        float nodeRowStartX = -BiomePanelWidth * Half + BiomeNodeRowLeftOffset;
        int firstLevel = biomeIndex * LevelsPerBiome + StoryModeSession.FirstLevel;

        for (int column = 0; column < LevelsPerBiome; column++)
        {
            int level = firstLevel + column;

            if (StoryModeSession.IsValidLevel(level) == false)
                continue;

            float x = nodeRowStartX + NodeWidth * Half + column * (NodeWidth + NodeSpacingX);
            BuildLevelNode(band, level, new Vector2(x, 0f));
        }
    }

    private void BuildLevelNode(RectTransform parent, int level, Vector2 position)
    {
        int index = level - StoryModeSession.FirstLevel;
        Button button = CreateButton(parent, "Level" + level, LockedColor, NodePixelsPerUnitMultiplier);
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(Half, Half);
        rect.anchorMax = new Vector2(Half, Half);
        rect.pivot = new Vector2(Half, Half);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(NodeWidth, NodeHeight);

        int capturedLevel = level;
        button.onClick.AddListener(() => SelectLevel(capturedLevel));

        TMP_Text label = CreateText(
            rect,
            "Label",
            string.Empty,
            LevelFontSize,
            FontStyles.Bold,
            TextAlignmentOptions.Center,
            WhiteColor);
        label.margin = new Vector4(NodeTextPadding, NodeTextPadding, NodeTextPadding, NodeTextPadding);
        Stretch(label.rectTransform);

        _nodeImages[index] = button.targetGraphic as Image;
        _nodeButtons[index] = button;
        _nodeLabels[index] = label;
    }

    private void BuildMuteIndicator(RectTransform root)
    {
        Button muteIndicator = CreateButton(
            root,
            "MuteIndicator",
            MuteIndicatorColor,
            MuteIndicatorPixelsPerUnitMultiplier);
        RectTransform rect = muteIndicator.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-MuteIndicatorRightOffset, MuteIndicatorTopOffset);
        rect.sizeDelta = new Vector2(MuteIndicatorWidth, MuteIndicatorHeight);

        TMP_Text label = CreateText(
            rect,
            "Label",
            "Звук выключен — нажмите, чтобы включить",
            MuteIndicatorFontSize,
            FontStyles.Bold,
            TextAlignmentOptions.Center,
            WhiteColor);
        label.margin = new Vector4(MuteIndicatorTextPadding, 0f, MuteIndicatorTextPadding, 0f);
        Stretch(label.rectTransform);

        MuteIndicatorView indicatorView = gameObject.AddComponent<MuteIndicatorView>();
        indicatorView.Bind(muteIndicator);
    }

    private void BuildFooter(RectTransform root)
    {
        _footerLabel = CreateText(
            root,
            "FooterLabel",
            string.Empty,
            FooterFontSize,
            FontStyles.Normal,
            TextAlignmentOptions.Center,
            FooterColor);
        RectTransform footerRect = _footerLabel.rectTransform;
        footerRect.anchorMin = new Vector2(Half, 0f);
        footerRect.anchorMax = new Vector2(Half, 0f);
        footerRect.pivot = new Vector2(Half, 0f);
        footerRect.anchoredPosition = new Vector2(0f, FooterBottomOffset);
        footerRect.sizeDelta = new Vector2(FooterWidth, FooterHeight);
    }

    private Button CreateButton(Transform parent, string objectName, Color color, float pixelsPerUnitMultiplier)
    {
        Image image = CreateSpriteImage(parent, objectName, _buttonSprite, color, pixelsPerUnitMultiplier);
        image.raycastTarget = true;

        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;
        colors.normalColor = WhiteColor;
        colors.highlightedColor = NodeHighlightedColor;
        colors.pressedColor = NodePressedColor;
        colors.selectedColor = WhiteColor;
        colors.disabledColor = WhiteColor;
        colors.fadeDuration = ButtonFadeDuration;
        button.colors = colors;
        return button;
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
        RectTransform rect = CreateRect(parent, objectName);
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = ResolveFont();
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.alignment = alignment;
        text.color = color;
        text.text = content;
        text.raycastTarget = false;
        text.richText = true;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        return text;
    }

    private TMP_FontAsset ResolveFont()
    {
        if (_fontAsset != null)
            return _fontAsset;

        return TMP_Settings.defaultFontAsset;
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
