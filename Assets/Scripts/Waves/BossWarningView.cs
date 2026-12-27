using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BossWarningView : MonoBehaviour
{
    private const float ReferenceWidth = 1920f;
    private const float ReferenceHeight = 1080f;
    private const float ScaleMatch = 0.5f;
    private const int CanvasSortingOrder = -10;
    private const float Half = 0.5f;

    private const float PanelWidth = 640f;
    private const float PanelHeight = 340f;
    private const float PanelPixelsPerUnitMultiplier = 2.5f;
    private const float TitlePlateTop = 16f;
    private const float TitlePlateWidth = 540f;
    private const float TitlePlateHeight = 68f;
    private const float TitlePixelsPerUnitMultiplier = 2f;
    private const float LabelTop = 24f;
    private const float LabelHeight = 58f;
    private const float LabelWidth = 600f;
    private const float CountOffsetY = -44f;
    private const float CountHeight = 230f;
    private const float CountWidth = 600f;
    private const int LabelFontSize = 40;
    private const int CountFontSize = 176;
    private const float OutlineWidth = 0.25f;

    private const string LabelText = "БОСС ПРИБЛИЖАЕТСЯ";
    private const string FallbackFontResource = "Fonts & Materials/LiberationSans SDF";

    private static readonly Color PanelColor = new Color(0f, 0.5490196f, 1f, 0.95f);
    private static readonly Color TitlePlateColor = new Color(0f, 0.5490196f, 1f, 1f);
    private static readonly Color LabelColor = new Color(1f, 0.82f, 0.45f, 1f);
    private static readonly Color CountColor = new Color(1f, 0.32f, 0.22f, 1f);
    private static readonly Color OutlineColor = new Color(0f, 0f, 0f, 0.9f);

    private Sprite _panelSprite;
    private Sprite _titleSprite;

    private GameObject _root;
    private TMP_Text _countLabel;
    private int _lastSeconds = -1;

    public static BossWarningView Create(Transform parent, Sprite panelSprite = null, Sprite titleSprite = null)
    {
        GameObject host = new GameObject(nameof(BossWarningView));

        if (parent != null)
            host.transform.SetParent(parent, false);

        BossWarningView view = host.AddComponent<BossWarningView>();
        view._panelSprite = panelSprite;
        view._titleSprite = titleSprite;
        return view;
    }

    public void Show(float seconds)
    {
        EnsureBuilt();
        _root.SetActive(true);
        SetSecondsRemaining(seconds);
    }

    public void SetSecondsRemaining(float seconds)
    {
        if (_root == null || _countLabel == null)
            return;

        int displayedSeconds = Mathf.Max(0, Mathf.CeilToInt(seconds));

        if (displayedSeconds == _lastSeconds)
            return;

        _lastSeconds = displayedSeconds;
        _countLabel.text = displayedSeconds.ToString();
    }

    public void Hide()
    {
        _lastSeconds = -1;

        if (_root != null)
            _root.SetActive(false);
    }

    private static TMP_FontAsset ResolveFont()
    {
        if (TMP_Settings.defaultFontAsset != null)
            return TMP_Settings.defaultFontAsset;

        return Resources.Load<TMP_FontAsset>(FallbackFontResource);
    }

    private static void ApplySprite(Image image, Sprite sprite, float pixelsPerUnitMultiplier)
    {
        if (image == null || sprite == null)
            return;

        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
    }

    private void EnsureBuilt()
    {
        if (_root != null)
            return;

        GameObject canvasObject = new GameObject("BossWarningCanvas", typeof(RectTransform));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = CanvasSortingOrder;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = ScaleMatch;

        _root = canvasObject;

        RectTransform panelRect = CreateRect(canvasObject.transform, "BossWarningPanel");
        panelRect.anchorMin = new Vector2(Half, Half);
        panelRect.anchorMax = new Vector2(Half, Half);
        panelRect.pivot = new Vector2(Half, Half);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);

        Image panel = CreateImage(panelRect, "Panel", PanelColor);
        ApplySprite(panel, _panelSprite, PanelPixelsPerUnitMultiplier);
        Stretch(panel.rectTransform);

        Image titlePlate = CreateImage(panelRect, "TitlePlate", TitlePlateColor);
        ApplySprite(titlePlate, _titleSprite, TitlePixelsPerUnitMultiplier);
        RectTransform titlePlateRect = titlePlate.rectTransform;
        titlePlateRect.anchorMin = new Vector2(Half, 1f);
        titlePlateRect.anchorMax = new Vector2(Half, 1f);
        titlePlateRect.pivot = new Vector2(Half, 1f);
        titlePlateRect.anchoredPosition = new Vector2(0f, -TitlePlateTop);
        titlePlateRect.sizeDelta = new Vector2(TitlePlateWidth, TitlePlateHeight);

        TMP_Text label = CreateText(panelRect, "WarningLabel");
        label.text = LabelText;
        label.fontSize = LabelFontSize;
        label.color = LabelColor;
        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = new Vector2(Half, 1f);
        labelRect.anchorMax = new Vector2(Half, 1f);
        labelRect.pivot = new Vector2(Half, 1f);
        labelRect.anchoredPosition = new Vector2(0f, -LabelTop);
        labelRect.sizeDelta = new Vector2(LabelWidth, LabelHeight);

        _countLabel = CreateText(panelRect, "CountLabel");
        _countLabel.fontSize = CountFontSize;
        _countLabel.color = CountColor;
        RectTransform countRect = _countLabel.rectTransform;
        countRect.anchorMin = new Vector2(Half, Half);
        countRect.anchorMax = new Vector2(Half, Half);
        countRect.pivot = new Vector2(Half, Half);
        countRect.anchoredPosition = new Vector2(0f, CountOffsetY);
        countRect.sizeDelta = new Vector2(CountWidth, CountHeight);

        _root.SetActive(false);
    }

    private static RectTransform CreateRect(Transform parent, string objectName)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform));
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        return rect;
    }

    private static Image CreateImage(Transform parent, string objectName, Color color)
    {
        RectTransform rect = CreateRect(parent, objectName);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static TMP_Text CreateText(Transform parent, string objectName)
    {
        RectTransform rect = CreateRect(parent, objectName);
        TMP_Text text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = ResolveFont();
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.outlineWidth = OutlineWidth;
        text.outlineColor = OutlineColor;
        text.raycastTarget = false;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
