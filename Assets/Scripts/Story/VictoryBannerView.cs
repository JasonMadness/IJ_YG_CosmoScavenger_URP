using UnityEngine;
using UnityEngine.UI;

public sealed class VictoryBannerView : MonoBehaviour
{
    private const float IntroDuration = 0.5f;
    private const float IntroStartScale = 0.55f;
    private const float IntroOvershoot = 1.14f;
    private const float SettleDuration = 0.22f;
    private const float PulseAmplitude = 0.025f;
    private const float PulseFrequency = 3.2f;
    private const float FadeSpeed = 6f;
    private const float HiddenAlpha = 0f;
    private const float VisibleAlpha = 1f;
    private const float EasePower = 3f;

    [SerializeField] private CanvasGroup _group;
    [SerializeField] private RectTransform _titleRect;
    [SerializeField] private Text _titleLabel;
    [SerializeField] private Text _partLabel;

    private float _elapsed;
    private bool _visible;

    private void Update()
    {
        if (_visible == false)
            return;

        _elapsed += Time.unscaledDeltaTime;

        if (_group != null)
            _group.alpha = Mathf.MoveTowards(_group.alpha, VisibleAlpha, FadeSpeed * Time.unscaledDeltaTime);

        if (_titleRect != null)
        {
            float scale = EvaluateScale(_elapsed);
            _titleRect.localScale = new Vector3(scale, scale, scale);
        }
    }

    public void Show(int level, bool partExpected)
    {
        _visible = true;
        _elapsed = 0f;
        gameObject.SetActive(true);

        if (_group != null)
            _group.alpha = HiddenAlpha;

        if (_titleRect != null)
            _titleRect.localScale = Vector3.one * IntroStartScale;

        if (_titleLabel != null)
            _titleLabel.text = "УРОВЕНЬ " + level + " ПРОЙДЕН!";

        if (_partLabel != null)
        {
            _partLabel.text = partExpected
                ? "Из босса выпала запчасть корабля..."
                : "Эта запчасть уже собрана ранее";
        }
    }

    public void SetPartCollected(int parts, int totalParts, bool storyFinished, bool newPart)
    {
        if (_partLabel == null)
            return;

        if (newPart == false)
        {
            _partLabel.text = storyFinished
                ? "Запчасти: " + parts + " / " + totalParts + ". Корабль починен! Бесконечный режим открыт!"
                : "Запчасти: " + parts + " / " + totalParts;
            return;
        }

        _partLabel.text = storyFinished
            ? "Запчасть получена: " + parts + " / " + totalParts + ". Корабль починен! Бесконечный режим открыт!"
            : "Запчасть получена: " + parts + " / " + totalParts;
    }

    public void Hide()
    {
        _visible = false;
        gameObject.SetActive(false);
    }

    private static float EvaluateScale(float elapsed)
    {
        if (elapsed < IntroDuration)
        {
            float progress = Mathf.Clamp01(elapsed / IntroDuration);
            float eased = 1f - Mathf.Pow(1f - progress, EasePower);
            return Mathf.Lerp(IntroStartScale, IntroOvershoot, eased);
        }

        float settleElapsed = elapsed - IntroDuration;
        float pulse = Mathf.Sin(elapsed * PulseFrequency) * PulseAmplitude;

        if (settleElapsed < SettleDuration)
        {
            float settleProgress = Mathf.Clamp01(settleElapsed / SettleDuration);
            return Mathf.Lerp(IntroOvershoot, 1f, settleProgress) + pulse;
        }

        return 1f + pulse;
    }
}
