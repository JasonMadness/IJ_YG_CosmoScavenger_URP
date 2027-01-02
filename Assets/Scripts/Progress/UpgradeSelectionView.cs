using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeSelectionView : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private UpgradeCatalog _catalog;
    [SerializeField] private GameObject _panel;
    [SerializeField] private Button[] _optionButtons;
    [SerializeField] private TMP_Text[] _optionLabels;
    [SerializeField] private Button _rerollButton;
    [SerializeField] private TMP_Text _rerollLabel;
    [SerializeField] private Sprite _cardFillSprite;
    [SerializeField] private RewardedAdService _rewardedAds;

    [Header("Веса редкости")]
    [SerializeField] private float _commonWeight = 70f;
    [SerializeField] private float _rareWeight = 25f;
    [SerializeField] private float _epicWeight = 5f;

    [Header("Множители весов после реролла")]
    [SerializeField] private float _rerollCommonMultiplier = 0.8f;
    [SerializeField] private float _rerollNonCommonMultiplier = 1.25f;

    private readonly List<PlayerUpgrade> _options = new();
    private readonly List<Image> _optionFrames = new();
    private int _pendingSelections;
    private bool _weaponSelectionOffered;
    private bool _weaponSelection;
    private bool _rerollUsed;
    private bool _rerollInProgress;
    private bool _hasHiddenAlternatives;

    public bool IsOpen => _panel != null && _panel.activeSelf;

    public event System.Action PauseNeeded;

    public event System.Action ResumeNeeded;

    private void Awake()
    {
        for (int i = 0; i < _optionButtons.Length; i++)
        {
            _optionFrames.Add(PrepareCardVisual(_optionButtons[i]));

            int index = i;
            _optionButtons[i].onClick.AddListener(() => Select(index));
        }

        if (_rerollButton != null)
            _rerollButton.onClick.AddListener(RequestReroll);

        _panel.SetActive(false);
    }

    public void OnLevelIncreased()
    {
        _pendingSelections++;

        if (_panel.activeSelf)
            return;

        ShowOptions();
    }

    public void Hide()
    {
        bool wasOpen = _panel != null && _panel.activeSelf;
        _pendingSelections = 0;
        _rerollUsed = false;
        _rerollInProgress = false;
        _hasHiddenAlternatives = false;

        if (_panel != null)
            _panel.SetActive(false);

        UpdateRerollButton();

        if (wasOpen)
            ResumeNeeded?.Invoke();
    }

    private void ShowOptions()
    {
        bool wasOpen = _panel.activeSelf;
        _rerollUsed = false;
        _rerollInProgress = false;

        _weaponSelection = _weaponSelectionOffered == false;
        _weaponSelectionOffered = true;

        FillOptions(applyRerollBonus: false);
        ApplyOptionsToUi();
        UpdateRerollButton();

        _panel.transform.SetAsLastSibling();
        _panel.SetActive(true);

        if (wasOpen == false)
            PauseNeeded?.Invoke();
    }

    private Image PrepareCardVisual(Button button)
    {
        Image background = button != null ? button.image : null;

        if (background == null)
            return null;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.25f, 1.25f, 1.25f, 1f);
        colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
        colors.selectedColor = Color.white;
        button.colors = colors;

        if (_cardFillSprite == null)
            return null;

        Image frame = null;
        Sprite frameSprite = background.sprite;

        if (frameSprite != null)
        {
            GameObject frameObject = new GameObject("Frame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            frameObject.transform.SetParent(button.transform, false);

            RectTransform frameRect = (RectTransform)frameObject.transform;
            frameRect.anchorMin = Vector2.zero;
            frameRect.anchorMax = Vector2.one;
            frameRect.offsetMin = Vector2.zero;
            frameRect.offsetMax = Vector2.zero;
            frameRect.SetAsFirstSibling();

            frame = frameObject.GetComponent<Image>();
            frame.sprite = frameSprite;
            frame.type = background.type;
            frame.preserveAspect = background.preserveAspect;
            frame.pixelsPerUnitMultiplier = background.pixelsPerUnitMultiplier;
            frame.raycastTarget = false;
        }

        background.sprite = _cardFillSprite;
        background.type = Image.Type.Simple;
        background.preserveAspect = false;

        return frame;
    }

    private void ApplyOptionsToUi()
    {
        for (int i = 0; i < _optionButtons.Length; i++)
        {
            bool hasOption = i < _options.Count;
            _optionButtons[i].gameObject.SetActive(hasOption);

            if (hasOption == false)
                continue;

            PlayerUpgrade upgrade = _options[i];
            string rarityColor = UpgradeRarityInfo.GetColorHex(upgrade.Rarity);
            string rarityTitle = UpgradeRarityInfo.GetTitle(upgrade.Rarity);

            Image frame = i < _optionFrames.Count ? _optionFrames[i] : null;
            Image background = _optionButtons[i].image;

            if (background != null)
            {
                background.color = frame != null
                    ? UpgradeRarityInfo.GetCardFillColor(upgrade.Rarity)
                    : UpgradeRarityInfo.GetCardFrameColor(upgrade.Rarity);
            }

            if (frame != null)
                frame.color = UpgradeRarityInfo.GetCardFrameColor(upgrade.Rarity);

            _optionLabels[i].text =
                $"<b>{upgrade.Title}</b>\n" +
                $"<size=20><color={rarityColor}><b>{rarityTitle}</b></color></size>\n" +
                upgrade.GetDescription(_player);
        }
    }

    private void FillOptions(bool applyRerollBonus)
    {
        _options.Clear();

        List<PlayerUpgrade> available = new();

        foreach (PlayerUpgrade upgrade in _catalog.Upgrades)
        {
            if (upgrade == null || upgrade.IsAvailable(_player) == false)
                continue;

            if ((upgrade is WeaponUpgrade) != _weaponSelection)
                continue;

            available.Add(upgrade);
        }

        int count = Mathf.Min(_optionButtons.Length, available.Count);
        _hasHiddenAlternatives = available.Count > count;

        for (int i = 0; i < count; i++)
        {
            int index = PickWeightedIndex(available, applyRerollBonus);
            _options.Add(available[index]);
            available.RemoveAt(index);
        }
    }

    private int PickWeightedIndex(List<PlayerUpgrade> available, bool applyRerollBonus)
    {
        float totalWeight = 0f;

        for (int i = 0; i < available.Count; i++)
            totalWeight += GetWeight(available[i], applyRerollBonus);

        if (totalWeight <= 0f)
            return Random.Range(0, available.Count);

        float roll = Random.value * totalWeight;

        for (int i = 0; i < available.Count; i++)
        {
            roll -= GetWeight(available[i], applyRerollBonus);

            if (roll <= 0f)
                return i;
        }

        return available.Count - 1;
    }

    private float GetWeight(PlayerUpgrade upgrade, bool applyRerollBonus)
    {
        float weight;

        switch (upgrade.Rarity)
        {
            case UpgradeRarity.Rare:
                weight = _rareWeight;
                break;
            case UpgradeRarity.Epic:
                weight = _epicWeight;
                break;
            default:
                weight = _commonWeight;
                break;
        }

        weight = Mathf.Max(0f, weight);

        if (applyRerollBonus == false)
            return weight;

        float multiplier = upgrade.Rarity == UpgradeRarity.Common
            ? _rerollCommonMultiplier
            : _rerollNonCommonMultiplier;

        return weight * Mathf.Max(0f, multiplier);
    }

    private void RequestReroll()
    {
        if (CanReroll() == false)
            return;

        _rerollInProgress = true;
        UpdateRerollButton();
        _rewardedAds.ShowRewarded(RewardedAdService.UpgradeRerollPlacement, OnRerollAdCompleted);
    }

    private void OnRerollAdCompleted(bool success)
    {
        _rerollInProgress = false;

        if (success == false || _panel.activeSelf == false || _pendingSelections <= 0)
        {
            UpdateRerollButton();
            return;
        }

        _rerollUsed = true;
        FillOptions(applyRerollBonus: true);
        ApplyOptionsToUi();
        UpdateRerollButton();
    }

    private bool CanReroll()
    {
        return _rewardedAds != null
            && _hasHiddenAlternatives
            && _rerollUsed == false
            && _rerollInProgress == false;
    }

    private void UpdateRerollButton()
    {
        if (_rerollButton == null)
            return;

        _rerollButton.interactable = CanReroll();

        if (_rerollLabel == null)
            return;

        if (_rerollInProgress)
            _rerollLabel.text = "Загрузка рекламы...";
        else if (_rerollUsed)
            _rerollLabel.text = "Реролл использован";
        else if (_rewardedAds == null)
            _rerollLabel.text = "Реклама недоступна";
        else if (_hasHiddenAlternatives == false)
            _rerollLabel.text = "Других вариантов нет";
        else
            _rerollLabel.text = "Реролл за рекламу";
    }

    private void Select(int index)
    {
        if (_rerollInProgress)
            return;

        if (index < 0 || index >= _options.Count)
            return;

        _player.ApplyUpgrade(_options[index]);
        _pendingSelections--;

        if (_pendingSelections > 0)
        {
            ShowOptions();
            return;
        }

        _panel.SetActive(false);
        ResumeNeeded?.Invoke();
    }
}
