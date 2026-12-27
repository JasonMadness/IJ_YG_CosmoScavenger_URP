using UnityEngine;

public sealed class GameAudio : MonoBehaviour
{
    private const string LegacyVolumeKey = "game_audio_volume";
    private const string MusicVolumeKey = "game_audio_music_volume";
    private const string SfxVolumeKey = "game_audio_sfx_volume";
    private const string MuteKey = "game_audio_muted";
    private const float DefaultVolume = 1f;
    private const float MinVolume = 0f;
    private const float MaxVolume = 1f;
    private const int VolumeSteps = 10;
    private const float DuckedMusicMultiplier = 0.75f;
    private const float MutedListenerVolume = 0f;
    private const float UnmutedListenerVolume = 1f;
    private const int MutedValue = 1;
    private const int UnmutedValue = 0;

    private static GameAudio _instance;
    private static float _musicVolume = DefaultVolume;
    private static float _sfxVolume = DefaultVolume;
    private static bool _isUserMuted;
    private static bool _isMusicDucked;
    private static bool _isPaused;
    private static bool _isFocusLost;
    private static bool _isApplicationPaused;

    public static float MusicVolume => _musicVolume;

    public static float MusicPlaybackVolume => _musicVolume * (_isMusicDucked ? DuckedMusicMultiplier : 1f);

    public static float SfxVolume => _sfxVolume;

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

        float savedMusic = PlayerPrefs.GetFloat(MusicVolumeKey, PlayerPrefs.GetFloat(LegacyVolumeKey, DefaultVolume));
        _musicVolume = SnapVolume(savedMusic);
        _sfxVolume = SnapVolume(PlayerPrefs.GetFloat(SfxVolumeKey, DefaultVolume));
        _isUserMuted = PlayerPrefs.GetInt(MuteKey, UnmutedValue) == MutedValue;
        _isMusicDucked = false;
        _isPaused = false;
        _isFocusLost = false;
        _isApplicationPaused = false;

        ApplyVolume();
        holder.AddComponent<MusicPlayer>();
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

    public static void SetMusicVolume(float volume)
    {
        float snapped = SnapVolume(volume);

        if (Mathf.Approximately(_musicVolume, snapped))
            return;

        _musicVolume = snapped;
        PlayerPrefs.SetFloat(MusicVolumeKey, _musicVolume);
    }

    public static void SetSfxVolume(float volume)
    {
        float snapped = SnapVolume(volume);

        if (Mathf.Approximately(_sfxVolume, snapped))
            return;

        _sfxVolume = snapped;
        PlayerPrefs.SetFloat(SfxVolumeKey, _sfxVolume);
    }

    public static void SetUserMuted(bool muted)
    {
        if (_isUserMuted == muted)
            return;

        _isUserMuted = muted;
        PlayerPrefs.SetInt(MuteKey, _isUserMuted ? MutedValue : UnmutedValue);
        PlayerPrefs.Save();
        ApplyVolume();
    }

    public static void ToggleUserMute()
    {
        SetUserMuted(_isUserMuted == false);
    }

    public static void SetPaused(bool paused)
    {
        if (_isPaused == paused)
            return;

        _isPaused = paused;
        ApplyVolume();
    }

    public static void SetMusicDucked(bool ducked)
    {
        if (_isMusicDucked == ducked)
            return;

        _isMusicDucked = ducked;
    }

    private static float SnapVolume(float volume)
    {
        if (float.IsNaN(volume) || float.IsInfinity(volume))
            return DefaultVolume;

        float clamped = Mathf.Clamp(volume, MinVolume, MaxVolume);
        return Mathf.Round(clamped * VolumeSteps) / VolumeSteps;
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
        AudioListener.volume = IsEffectivelyMuted ? MutedListenerVolume : UnmutedListenerVolume;
    }
}
