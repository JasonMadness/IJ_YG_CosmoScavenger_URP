using UnityEngine;
using UnityEngine.UI;

public sealed class MuteIndicatorView : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void Awake()
    {
        if (_button != null)
            _button.onClick.AddListener(Unmute);

        Refresh();
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(Unmute);
    }

    private void Update()
    {
        Refresh();
    }

    public void Bind(Button button)
    {
        if (_button != null)
            _button.onClick.RemoveListener(Unmute);

        _button = button;

        if (_button != null)
            _button.onClick.AddListener(Unmute);

        Refresh();
    }

    private void Unmute()
    {
        GameAudio.SetUserMuted(false);
        Refresh();
    }

    private void Refresh()
    {
        if (_button == null)
            return;

        bool visible = GameAudio.IsUserMuted;

        if (_button.gameObject.activeSelf != visible)
            _button.gameObject.SetActive(visible);
    }
}
