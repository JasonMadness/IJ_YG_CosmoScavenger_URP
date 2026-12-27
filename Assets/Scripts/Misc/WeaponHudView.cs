using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponHudView : MonoBehaviour
{
    private const int MinMagazineSize = 1;
    private const float ReloadSliderMax = 1f;

    [SerializeField] private Weapon _weapon;
    [SerializeField] private Slider _ammoSlider;
    [SerializeField] private Slider _reloadSlider;
    [SerializeField] private TMP_Text _ammoLabel;
    [SerializeField] private TMP_Text _reloadLabel;

    private void OnEnable()
    {
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (_weapon == null)
            return;

        int magazineSize = _weapon.MagazineSize;
        int currentAmmo = _weapon.CurrentAmmo;

        if (_ammoSlider != null)
        {
            _ammoSlider.maxValue = Mathf.Max(MinMagazineSize, magazineSize);
            _ammoSlider.value = currentAmmo;
        }

        if (_ammoLabel != null)
            _ammoLabel.text = $"Патроны: {currentAmmo} / {magazineSize}";

        bool isReloading = _weapon.IsReloading;

        if (_reloadSlider != null)
        {
            _reloadSlider.maxValue = ReloadSliderMax;
            _reloadSlider.value = isReloading ? _weapon.ReloadProgress : 0f;
        }

        bool showReloadHint = currentAmmo < magazineSize;

        if (_reloadLabel != null)
        {
            _reloadLabel.gameObject.SetActive(showReloadHint);

            if (showReloadHint)
                _reloadLabel.text = isReloading ? "Перезарядка..." : "Нажмите R для перезарядки";
        }
    }
}
