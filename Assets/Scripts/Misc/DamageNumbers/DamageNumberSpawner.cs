using System.Collections.Generic;
using TMPro;
using UnityEngine;

public static class DamageNumberSpawner
{
    private const int PrewarmCount = 12;
    private const float FontSize = 6f;
    private const float BaseScale = 0.5f;
    private const int MinDisplayedDamage = 1;
    private const float OutlineWidth = 0.18f;
    private const int SortingOrder = 10;

    private static readonly Color MinRollColor = Color.white;
    private static readonly Color MaxRollColor = new Color(1f, 0.08f, 0.08f, 1f);
    private static readonly Color32 OutlineColor = new Color32(0, 0, 0, 190);
    private static readonly Queue<DamageNumber> Pool = new();

    private static Transform _root;

    public static void Show(Vector3 position, float damage, float roll01)
    {
        EnsureInitialized();

        DamageNumber number = Pool.Count > 0 ? Pool.Dequeue() : Create();
        number.gameObject.SetActive(true);
        number.Play(position, Mathf.Max(MinDisplayedDamage, Mathf.RoundToInt(damage)), GetColor(roll01));
    }

    public static void Release(DamageNumber number)
    {
        if (number == null)
            return;

        number.gameObject.SetActive(false);
        Pool.Enqueue(number);
    }

    private static void EnsureInitialized()
    {
        if (_root != null)
            return;

        Pool.Clear();
        _root = new GameObject("[DamageNumbers]").transform;

        for (int i = 0; i < PrewarmCount; i++)
            Pool.Enqueue(Create());
    }

    private static DamageNumber Create()
    {
        GameObject numberObject = new GameObject("DamageNumber");
        numberObject.transform.SetParent(_root, false);

        TextMeshPro text = numberObject.AddComponent<TextMeshPro>();
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;

        if (font == null)
            font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

        if (font != null)
            text.font = font;

        text.fontSize = FontSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        text.extraPadding = true;
        text.outlineWidth = OutlineWidth;
        text.outlineColor = OutlineColor;
        text.text = string.Empty;

        MeshRenderer textRenderer = numberObject.GetComponent<MeshRenderer>();

        if (textRenderer != null)
            textRenderer.sortingOrder = SortingOrder;

        DamageNumber number = numberObject.AddComponent<DamageNumber>();
        number.Initialize(text, BaseScale);
        numberObject.SetActive(false);

        return number;
    }

    private static Color GetColor(float roll01)
    {
        return Color.Lerp(MinRollColor, MaxRollColor, Mathf.Clamp01(roll01));
    }
}
