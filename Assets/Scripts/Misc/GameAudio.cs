using UnityEngine;

public sealed class GameAudio : MonoBehaviour
{
    private const string VolumeKey = "game_audio_volume";
    private const string MuteKey = "game_audio_muted";
    private const float DefaultVolume = 1f;
    private const float MinVolume = 0f;
    private const float MaxVolume = 1f;
    private const float MutedListenerVolume = 0f;
    private const int MutedValue = 1;
    private const int UnmutedValue = 0;

    private static GameAudio _instance;
    private static float _masterVolume = DefaultVolume;
    private static bool _isUserMuted;
    private static bool _isPaused;
    private static bool _isFocusLost;
    private static bool _isApplicationPaused;

    public static float MasterVolume => _masterVolume;

    public static bool IsUserMuted => _isUserMuted;

    public static bool IsEffectivelyMuted =>
        _isUserMuted || _isPaused || _isFocusLost || _isApplicationPaused;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (_instance != null)
            return;

        GameObject holder = new GameObject(nameof(GameAudio));
        DontDestroyOnLoad(holder);
        _instance = holder.AddComponent<GameAudio>();
        _masterVolume = Mathf.Clamp(PlayerPrefs.GetFloat(VolumeKey, DefaultVolume), MinVolume, MaxVolume);
        _isUserMuted = PlayerPrefs.GetInt(MuteKey, UnmutedValue) == MutedValue;
        _isPaused = false;
        _isFocusLost = false;
        _isApplicationPaused = false;
        ApplyVolume();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus == false)
            PlayerPrefs.Save();

        SetFocusLost(hasFocus == false);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
            PlayerPrefs.Save();

        SetApplicationPaused(pauseStatus);
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    public static void SetMasterVolume(float volume)
    {
        float clamped = Mathf.Clamp(volume, MinVolume, MaxVolume);

        if (Mathf.Approximately(_masterVolume, clamped))
            return;

        _masterVolume = clamped;
        PlayerPrefs.SetFloat(VolumeKey, _masterVolume);
        ApplyVolume();
    }

    public static void ToggleUserMute()
    {
        _isUserMuted = _isUserMuted == false;
        PlayerPrefs.SetInt(MuteKey, _isUserMuted ? MutedValue : UnmutedValue);
        PlayerPrefs.Save();
        ApplyVolume();
    }

    public static void SetPaused(bool paused)
    {
        if (_isPaused == paused)
            return;

        _isPaused = paused;
        ApplyVolume();
    }

    private static void SetFocusLost(bool focusLost)
    {
        if (_isFocusLost == focusLost)
            return;

        _isFocusLost = focusLost;
        ApplyVolume();
    }

    private static void SetApplicationPaused(bool paused)
    {
        if (_isApplicationPaused == paused)
            return;

        _isApplicationPaused = paused;
        ApplyVolume();
    }

    private static void ApplyVolume()
    {
        AudioListener.volume = IsEffectivelyMuted ? MutedListenerVolume : _masterVolume;
    }
}
