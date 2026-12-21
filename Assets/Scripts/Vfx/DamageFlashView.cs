using UnityEngine;
using UnityEngine.UI;

public sealed class DamageFlashView : MonoBehaviour
{
    private const float Duration = 0.4f;
    private const float FadePower = 2f;
    private const int OverlaySortingOrder = 1000;
    private const float ZeroAlpha = 0f;

    private static readonly Color FlashColor = new Color(1f, 0.06f, 0.05f, 0f);

    private Image _image;
    private float _elapsed;
    private float _peakAlpha;
    private bool _active;

    private void Update()
    {
        if (_active == false)
            return;

        _elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(_elapsed / Duration);
        float fade = Mathf.Pow(1f - progress, FadePower);
        _image.color = new Color(FlashColor.r, FlashColor.g, FlashColor.b, _peakAlpha * fade);

        if (progress >= 1f)
        {
            _active = false;
            _image.color = new Color(FlashColor.r, FlashColor.g, FlashColor.b, ZeroAlpha);
        }
    }

    public void Initialize()
    {
        GameObject canvasObject = new GameObject("Canvas");
        canvasObject.transform.SetParent(transform, false);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = OverlaySortingOrder;

        GameObject imageObject = new GameObject("Flash", typeof(RectTransform));
        imageObject.transform.SetParent(canvasObject.transform, false);
        _image = imageObject.AddComponent<Image>();
        _image.raycastTarget = false;
        _image.color = new Color(FlashColor.r, FlashColor.g, FlashColor.b, ZeroAlpha);

        RectTransform rectTransform = _image.rectTransform;
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    public void Play(float peakAlpha)
    {
        _peakAlpha = Mathf.Clamp01(peakAlpha);
        _elapsed = 0f;
        _active = true;
        _image.color = new Color(FlashColor.r, FlashColor.g, FlashColor.b, _peakAlpha);
    }
}
