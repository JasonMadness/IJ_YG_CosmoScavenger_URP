using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExperienceView : MonoBehaviour
{
    private const string LevelPrefix = "Уровень ";

    [SerializeField] private Experience _experience;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TMP_Text _levelLabel;

    private void Start()
    {
        OnExperienceChanged();
    }

    public void OnExperienceChanged()
    {
        _progressSlider.value = _experience.Progress;
        _levelLabel.text = LevelPrefix + _experience.Level;
    }
}
