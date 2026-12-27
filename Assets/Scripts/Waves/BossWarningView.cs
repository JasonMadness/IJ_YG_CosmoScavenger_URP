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
    private const float BorderThickness = 2f;
    private const float LabelTop = 26f;
    private const float LabelHeight = 58f;
    private const float LabelWidth = 600f;
    private const float CountOffsetY = -44f;
    private const float CountHeight = 230f;
    private const float CountWidth = 600f;
    private const int LabelFontSize = 40;
    private const int CountFontSize = 176;
    private const float OutlineDistance = 3f;

    private const string LabelText = "БОСС ПРИБЛИЖАЕТСЯ";

    private static readonly Color FrameColor = new Color(0.42f, 0.33f, 0.22f, 0.95f);
    private static readonly Color BackgroundColor = new Color(0.02f, 0.02f, 0.03f, 0.78f);
    private static readonly Color LabelColor = new Color(1f, 0.82f, 0.38f, 1f);
    private static readonly Color CountColor = new Color(0.95f, 0.18f, 0.12f, 1f);
    private static readonly Color OutlineColor = new Color(0f, 0f, 0f, 0.9f);

    private GameObject _root;
    private Text _countLabel;
    private int _lastSeconds = -1;

    public static BossWarningView Create(Transform parent)
    {
        GameObject host = new GameObject(nameof(BossWarningView));

        if (parent != null)
            host.transform.SetParent(parent, false);

        return host.AddComponent<BossWarningView>();
    }

    private void Awake()
    {
        EnsureBuilt();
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

        Image frame = CreateImage(panelRect, "Frame", FrameColor);
        Stretch(frame.rectTransform);

        Image background = CreateImage(panelRect, "Background", BackgroundColor);
        Inset(background.rectTransform, BorderThickness, BorderThickness, BorderThickness, BorderThickness);

        Text label = CreateText<Text>(panelRect, "WarningLabel");
        label.text = LabelText;
        label.fontSize = LabelFontSize;
        label.color = LabelColor;
        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = new Vector2(Half, 1f);
        labelRect.anchorMax = new Vector2(Half, 1f);
        labelRect.pivot = new Vector2(Half, 1f);
        labelRect.anchoredPosition = new Vector2(0f, -LabelTop);
        labelRect.sizeDelta = new Vector2(LabelWidth, LabelHeight);
        AddOutline(label);

        _countLabel = CreateText<Text>(panelRect, "CountLabel");
        _countLabel.fontSize = CountFontSize;
        _countLabel.color = CountColor;
        RectTransform countRect = _countLabel.rectTransform;
        countRect.anchorMin = new Vector2(Half, Half);
        countRect.anchorMax = new Vector2(Half, Half);
        countRect.pivot = new Vector2(Half, Half);
        countRect.anchoredPosition = new Vector2(0f, CountOffsetY);
        countRect.sizeDelta = new Vector2(CountWidth, CountHeight);
        AddOutline(_countLabel);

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

    private static T CreateText<T>(Transform parent, string objectName) where T : Text
    {
        RectTransform rect = CreateRect(parent, objectName);
        T text = rect.gameObject.AddComponent<T>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static void AddOutline(Text text)
    {
        Outline outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = OutlineColor;
        outline.effectDistance = new Vector2(OutlineDistance, -OutlineDistance);
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void Inset(RectTransform rect, float left, float right, float top, float bottom)
    {
        Stretch(rect);
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }
}
