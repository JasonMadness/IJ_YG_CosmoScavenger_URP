using UnityEngine;
using UnityEngine.UI;

public class WeaponHudView : MonoBehaviour
{
    [SerializeField] private Weapon _weapon;
    [SerializeField] private Slider _ammoSlider;
    [SerializeField] private Slider _reloadSlider;
    [SerializeField] private Text _ammoLabel;
    [SerializeField] private Text _reloadLabel;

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
            _ammoSlider.maxValue = Mathf.Max(1, magazineSize);
            _ammoSlider.value = currentAmmo;
        }

        if (_ammoLabel != null)
            _ammoLabel.text = $"Патроны: {currentAmmo} / {magazineSize}";

        bool isReloading = _weapon.IsReloading;

        if (_reloadSlider != null)
        {
            _reloadSlider.maxValue = 1f;
            _reloadSlider.value = isReloading ? _weapon.ReloadProgress : 0f;
        }

        if (_reloadLabel != null)
            _reloadLabel.text = isReloading ? "Перезарядка..." : "Перезарядка";
    }
}
