using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UiFactory;

public sealed class BossWarningView : MonoBehaviour
{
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

    private void EnsureBuilt()
    {
        if (_root != null)
            return;

        GameObject canvasObject = CreateOverlayCanvas(transform, "BossWarningCanvas", CanvasSortingOrder);

        _root = canvasObject;

        RectTransform panelRect = CreateRect(canvasObject.transform, "BossWarningPanel");
        Place(panelRect, new Vector2(Half, Half), new Vector2(Half, Half), Vector2.zero, new Vector2(PanelWidth, PanelHeight));

        Image panel = CreateImage(panelRect, "Panel", PanelColor);
        ApplySprite(panel, _panelSprite, PanelPixelsPerUnitMultiplier);
        Stretch(panel.rectTransform);

        Image titlePlate = CreateImage(panelRect, "TitlePlate", TitlePlateColor);
        ApplySprite(titlePlate, _titleSprite, TitlePixelsPerUnitMultiplier);
        RectTransform titlePlateRect = titlePlate.rectTransform;
        Place(titlePlateRect, new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector2(0f, -TitlePlateTop), new Vector2(TitlePlateWidth, TitlePlateHeight));

        TMP_Text label = CreateText(panelRect, "WarningLabel");
        label.text = LabelText;
        label.fontSize = LabelFontSize;
        label.color = LabelColor;
        RectTransform labelRect = label.rectTransform;
        Place(labelRect, new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector2(0f, -LabelTop), new Vector2(LabelWidth, LabelHeight));

        _countLabel = CreateText(panelRect, "CountLabel");
        _countLabel.fontSize = CountFontSize;
        _countLabel.color = CountColor;
        RectTransform countRect = _countLabel.rectTransform;
        Place(countRect, new Vector2(Half, Half), new Vector2(Half, Half), new Vector2(0f, CountOffsetY), new Vector2(CountWidth, CountHeight));

        _root.SetActive(false);
    }

    private static TMP_Text CreateText(Transform parent, string objectName)
    {
        TMP_Text text = CreateLabel(parent, objectName, null, FontStyles.Bold, TextAlignmentOptions.Center);
        text.outlineWidth = OutlineWidth;
        text.outlineColor = OutlineColor;
        return text;
    }
}
