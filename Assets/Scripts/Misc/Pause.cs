using UnityEngine;

public class Pause : MonoBehaviour
{
    private const float PausedTimeScale = 0f;
    private const float NormalTimeScale = 1f;

    private int _pauseRequests;
    private int _audioPauseRequests;

    private void OnEnable()
    {
        _pauseRequests = 0;
        _audioPauseRequests = 0;
        ApplyState();
    }

    private void OnDisable()
    {
        _pauseRequests = 0;
        _audioPauseRequests = 0;
        Time.timeScale = NormalTimeScale;
        GameAudio.SetPaused(false);
    }

    public void OnPauseNeeded()
    {
        _pauseRequests++;
        _audioPauseRequests++;
        ApplyState();
    }

    public void OnResumeNeeded()
    {
        if (_pauseRequests > 0)
            _pauseRequests--;

        if (_audioPauseRequests > 0)
            _audioPauseRequests--;

        ApplyState();
    }

    public void OnSilentPauseNeeded()
    {
        _pauseRequests++;
        ApplyState();
    }

    public void OnSilentResumeNeeded()
    {
        if (_pauseRequests > 0)
            _pauseRequests--;

        ApplyState();
    }

    private void ApplyState()
    {
        bool isPaused = _pauseRequests > 0;
        Time.timeScale = isPaused ? PausedTimeScale : NormalTimeScale;
        GameAudio.SetPaused(_audioPauseRequests > 0);
    }
}
