using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UiFactory;

public sealed class BossHealthBarView : MonoBehaviour
{
    private const int CanvasSortingOrder = -10;
    private const float Half = 0.5f;

    private const float BarWidth = 820f;
    private const float BarHeight = 44f;
    private const float BarTop = 132f;
    private const float LabelHeight = 30f;
    private const float LabelGap = 4f;
    private const float LabelWidth = 400f;
    private const float TitlePlateWidth = 300f;
    private const float TitlePlateHeight = 38f;
    private const float TitlePlateOffset = 2f;
    private const float FramePixelsPerUnitMultiplier = 1f;
    private const float TitlePixelsPerUnitMultiplier = 2f;
    private const float BorderThickness = 2f;
    private const float TrackHorizontalInset = 10f;
    private const float TrackVerticalInset = 8f;
    private const float PhaseMarkWidth = 5f;
    private const float PhaseMarkTickWidth = 1.5f;
    private const float PhaseMarkHeightOverflow = 8f;
    private const int PercentFontSize = 26;
    private const int BossLabelFontSize = 24;
    private const float OutlineWidth = 0.2f;

    private const float PercentMultiplier = 100f;
    private const string PercentFormat = "0.0";
    private const string PercentSuffix = "%";
    private const string BossLabelText = "БОСС";

    private static readonly Color FrameColor = new Color(0f, 0.5490196f, 1f, 0.95f);
    private static readonly Color TitlePlateColor = new Color(0f, 0.5490196f, 1f, 1f);
    private static readonly Color BackgroundColor = new Color(0.015f, 0.025f, 0.055f, 0.96f);
    private static readonly Color TrackColor = new Color(0.16f, 0.03f, 0.04f, 1f);
    private static readonly Color FillColor = new Color(0.86f, 0.12f, 0.1f, 1f);
    private static readonly Color FillShineColor = new Color(1f, 0.55f, 0.45f, 0.18f);
    private static readonly Color PercentColor = new Color(1f, 0.96f, 0.88f, 1f);
    private static readonly Color BossLabelColor = new Color(1f, 1f, 1f, 1f);
    private static readonly Color OutlineColor = new Color(0f, 0f, 0f, 0.85f);
    private static readonly Color PhaseMarkColor = new Color(0.02f, 0.02f, 0.02f, 0.85f);
    private static readonly Color PhaseTickColor = new Color(1f, 0.82f, 0.45f, 0.95f);

    private Sprite _frameSprite;
    private Sprite _titleSprite;

    private Health _health;
    private GameObject _root;
    private RectTransform _fillRect;
    private RectTransform _phase2Mark;
    private RectTransform _phase3Mark;
    private TMP_Text _percentLabel;

    public static BossHealthBarView Create(Transform parent, Sprite frameSprite = null, Sprite titleSprite = null)
    {
        GameObject host = new GameObject(nameof(BossHealthBarView));

        if (parent != null)
            host.transform.SetParent(parent, false);

        BossHealthBarView view = host.AddComponent<BossHealthBarView>();
        view._frameSprite = frameSprite;
        view._titleSprite = titleSprite;
        return view;
    }

    private void OnDestroy()
    {
        if (_health != null)
        {
            _health.HealthChanged -= Refresh;
            _health.Died -= HandleDied;
        }

        _health = null;
    }

    public void Bind(Health health, float phase2Threshold, float phase3Threshold)
    {
        EnsureBuilt();
        Unbind();

        _health = health;

        if (_health == null)
            return;

        PlacePhaseMark(_phase2Mark, phase2Threshold);
        PlacePhaseMark(_phase3Mark, phase3Threshold);
        _health.HealthChanged += Refresh;
        _health.Died += HandleDied;
        _root.SetActive(true);
        Refresh();
    }

    public void Unbind()
    {
        if (_health != null)
        {
            _health.HealthChanged -= Refresh;
            _health.Died -= HandleDied;
        }

        _health = null;

        if (_root != null)
            _root.SetActive(false);
    }

    private void HandleDied()
    {
        Unbind();
    }

    private void Refresh()
    {
        if (_health == null || _fillRect == null || _percentLabel == null)
            return;

        float progress = _health.MaxHealth > 0f
            ? Mathf.Clamp01(_health.CurrentHealth / _health.MaxHealth)
            : 0f;

        _fillRect.anchorMax = new Vector2(progress, 1f);
        float percent = progress * PercentMultiplier;
        _percentLabel.text = percent.ToString(PercentFormat, CultureInfo.InvariantCulture) + PercentSuffix;
    }

    private static void PlacePhaseMark(RectTransform mark, float threshold)
    {
        if (mark == null)
            return;

        float x = Mathf.Clamp01(threshold);
        mark.anchorMin = new Vector2(x, Half);
        mark.anchorMax = new Vector2(x, Half);
    }

    private void EnsureBuilt()
    {
        if (_root != null)
            return;

        GameObject canvasObject = CreateOverlayCanvas(transform, "BossHealthBarCanvas", CanvasSortingOrder);

        _root = canvasObject;

        RectTransform barRect = CreateRect(canvasObject.transform, "BossHealthBar");
        Place(barRect, new Vector2(Half, 1f), new Vector2(Half, 1f), new Vector2(0f, -BarTop), new Vector2(BarWidth, BarHeight));

        Image titlePlate = CreateImage(barRect, "TitlePlate", TitlePlateColor);
        ApplySprite(titlePlate, _titleSprite, TitlePixelsPerUnitMultiplier);
        RectTransform titlePlateRect = titlePlate.rectTransform;
        Place(titlePlateRect, new Vector2(Half, 1f), new Vector2(Half, 0f), new Vector2(0f, LabelGap - TitlePlateOffset), new Vector2(TitlePlateWidth, TitlePlateHeight));

        TMP_Text bossLabel = CreateText(barRect, "BossLabel", BossLabelFontSize, BossLabelColor);
        bossLabel.text = BossLabelText;
        RectTransform labelRect = bossLabel.rectTransform;
        Place(labelRect, new Vector2(Half, 1f), new Vector2(Half, 0f), new Vector2(0f, LabelGap), new Vector2(LabelWidth, LabelHeight));

        Image frame = CreateImage(barRect, "Frame", FrameColor);
        ApplySprite(frame, _frameSprite, FramePixelsPerUnitMultiplier);
        Stretch(frame.rectTransform);

        Image background = CreateImage(barRect, "Background", BackgroundColor);
        Inset(background.rectTransform, BorderThickness, BorderThickness, BorderThickness, BorderThickness);

        Image track = CreateImage(barRect, "Track", TrackColor);
        Inset(track.rectTransform, TrackHorizontalInset, TrackHorizontalInset, TrackVerticalInset, TrackVerticalInset);

        Image fill = CreateImage(track.transform, "Fill", FillColor);
        _fillRect = fill.rectTransform;
        Stretch(_fillRect);

        Image shine = CreateImage(fill.transform, "Shine", FillShineColor);
        shine.rectTransform.anchorMin = new Vector2(0f, Half);
        shine.rectTransform.anchorMax = Vector2.one;
        shine.rectTransform.offsetMin = Vector2.zero;
        shine.rectTransform.offsetMax = Vector2.zero;

        float trackHeight = BarHeight - TrackVerticalInset * 2f;
        _phase2Mark = CreatePhaseMark(track.transform, "Phase2Mark", trackHeight);
        _phase3Mark = CreatePhaseMark(track.transform, "Phase3Mark", trackHeight);

        _percentLabel = CreateText(barRect, "PercentLabel", PercentFontSize, PercentColor);
        Stretch(_percentLabel.rectTransform);

        _percentLabel.text = PercentMultiplier.ToString(PercentFormat, CultureInfo.InvariantCulture) + PercentSuffix;
        _root.SetActive(false);
    }

    private static RectTransform CreatePhaseMark(Transform parent, string objectName, float trackHeight)
    {
        RectTransform mark = CreateRect(parent, objectName);
        Place(mark, new Vector2(Half, Half), new Vector2(Half, Half), Vector2.zero, new Vector2(PhaseMarkWidth, trackHeight + PhaseMarkHeightOverflow));

        Image backing = CreateImage(mark, "Backing", PhaseMarkColor);
        Stretch(backing.rectTransform);

        Image tick = CreateImage(mark, "Tick", PhaseTickColor);
        RectTransform tickRect = tick.rectTransform;
        tickRect.anchorMin = new Vector2(Half, 0f);
        tickRect.anchorMax = new Vector2(Half, 1f);
        tickRect.pivot = new Vector2(Half, Half);
        tickRect.sizeDelta = new Vector2(PhaseMarkTickWidth, 0f);
        tickRect.anchoredPosition = Vector2.zero;

        return mark;
    }

    private static TMP_Text CreateText(Transform parent, string objectName, int fontSize, Color color)
    {
        TMP_Text text = CreateLabel(parent, objectName, null, FontStyles.Bold, TextAlignmentOptions.Center);
        text.fontSize = fontSize;
        text.color = color;
        text.outlineWidth = OutlineWidth;
        text.outlineColor = OutlineColor;
        return text;
    }
}
