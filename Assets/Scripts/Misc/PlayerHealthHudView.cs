using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthHudView : MonoBehaviour
{
    private const float MinMaxHealth = 1f;
    private const float SliderMin = 0f;
    private const float SliderMax = 1f;

    [SerializeField] private Health _health;
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private TMP_Text _healthLabel;

    private void OnEnable()
    {
        if (_health != null)
            _health.HealthChanged += Refresh;

        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.HealthChanged -= Refresh;
    }

    private void Refresh()
    {
        if (_health == null)
            return;

        float maxHealth = Mathf.Max(MinMaxHealth, _health.MaxHealth);
        float currentHealth = Mathf.Clamp(_health.CurrentHealth, 0f, maxHealth);

        if (_healthSlider != null)
        {
            _healthSlider.minValue = SliderMin;
            _healthSlider.maxValue = SliderMax;
            _healthSlider.value = currentHealth / maxHealth;
        }

        if (_healthLabel != null)
            _healthLabel.text = $"Здоровье: {Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
    }
}
