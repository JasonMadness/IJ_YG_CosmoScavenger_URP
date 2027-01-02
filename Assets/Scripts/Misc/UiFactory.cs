using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class UiFactory
{
    private const float ReferenceWidth = 1920f;
    private const float ReferenceHeight = 1080f;
    private const float ScaleMatch = 0.5f;
    private const string FallbackFontResource = "Fonts & Materials/Jupiter SDF";

    public static GameObject CreateOverlayCanvas(Transform parent, string objectName, int sortingOrder)
    {
        GameObject canvasObject = new GameObject(objectName, typeof(RectTransform));
        canvasObject.transform.SetParent(parent, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = ScaleMatch;

        return canvasObject;
    }

    public static RectTransform CreateRect(Transform parent, string objectName)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform));
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        return rect;
    }

    public static Image CreateImage(Transform parent, string objectName, Color color, bool raycastTarget = false)
    {
        RectTransform rect = CreateRect(parent, objectName);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = raycastTarget;
        return image;
    }

    public static TMP_Text CreateLabel(
        Transform parent,
        string objectName,
        TMP_FontAsset preferredFont,
        FontStyles fontStyle,
        TextAlignmentOptions alignment)
    {
        RectTransform rect = CreateRect(parent, objectName);
        TMP_Text text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = ResolveFont(preferredFont);
        text.fontStyle = fontStyle;
        text.alignment = alignment;
        text.raycastTarget = false;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        return text;
    }

    public static void ApplySprite(Image image, Sprite sprite, float pixelsPerUnitMultiplier)
    {
        if (image == null || sprite == null)
            return;

        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
    }

    public static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static void Inset(RectTransform rect, float left, float right, float top, float bottom)
    {
        Stretch(rect);
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static TMP_FontAsset ResolveFont(TMP_FontAsset preferredFont)
    {
        if (preferredFont != null)
            return preferredFont;

        if (TMP_Settings.defaultFontAsset != null)
            return TMP_Settings.defaultFontAsset;

        return Resources.Load<TMP_FontAsset>(FallbackFontResource);
    }
}
