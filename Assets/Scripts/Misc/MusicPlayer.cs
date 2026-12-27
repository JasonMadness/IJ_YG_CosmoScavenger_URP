using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MusicPlayer : MonoBehaviour
{
    private const string MusicResourcePath = "Audio/Music";
    private const string MenuTrackMarker = "menutheme";
    private const string BattleTrackMarker = "battletheme";
    private const string MenuSceneName = "MenuScene";
    private const string MapSceneName = "LevelMapScene";
    private const string GameSceneName = "GameScene";

    private enum MusicMode
    {
        None,
        Menu,
        Battle
    }

    private AudioSource _source;
    private AudioClip[] _menuClips = Array.Empty<AudioClip>();
    private AudioClip[] _battleClips = Array.Empty<AudioClip>();
    private MusicMode _currentMode;
    private int _lastMenuIndex = -1;
    private int _lastBattleIndex = -1;
    private bool _sceneHandled;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();

        if (_source == null)
            _source = gameObject.AddComponent<AudioSource>();

        _source.playOnAwake = false;
        _source.loop = true;
        _source.spatialBlend = 0f;
        _source.volume = GameAudio.MusicPlaybackVolume;

        LoadClips();
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void Start()
    {
        if (_sceneHandled)
            return;

        _sceneHandled = true;
        ApplyScene(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void Update()
    {
        if (_source == null)
            return;

        float volume = GameAudio.MusicPlaybackVolume;

        if (Mathf.Approximately(_source.volume, volume) == false)
            _source.volume = volume;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode loadMode)
    {
        _sceneHandled = true;
        ApplyScene(scene);
    }

    private void ApplyScene(Scene scene)
    {
        MusicMode mode = ResolveMode(scene.name);

        if (mode == MusicMode.None)
        {
            StopMusic();
            _currentMode = MusicMode.None;
            return;
        }

        if (mode == MusicMode.Menu && _currentMode == MusicMode.Menu && _source.isPlaying)
            return;

        PlayRandom(mode);
    }

    private static MusicMode ResolveMode(string sceneName)
    {
        if (sceneName == MenuSceneName || sceneName == MapSceneName)
            return MusicMode.Menu;

        if (sceneName == GameSceneName)
            return MusicMode.Battle;

        return MusicMode.None;
    }

    private void PlayRandom(MusicMode mode)
    {
        AudioClip[] clips = mode == MusicMode.Menu ? _menuClips : _battleClips;

        if (clips == null || clips.Length == 0)
        {
            StopMusic();
            _currentMode = mode;
            Debug.LogWarning($"[{nameof(MusicPlayer)}] Нет треков для режима {mode} в Resources/{MusicResourcePath}.", this);
            return;
        }

        int lastIndex = mode == MusicMode.Menu ? _lastMenuIndex : _lastBattleIndex;
        int index = PickIndex(clips.Length, lastIndex);

        if (mode == MusicMode.Menu)
            _lastMenuIndex = index;
        else
            _lastBattleIndex = index;

        _currentMode = mode;
        _source.Stop();
        _source.clip = clips[index];
        _source.loop = true;
        _source.volume = GameAudio.MusicPlaybackVolume;
        _source.Play();
    }

    private static int PickIndex(int count, int lastIndex)
    {
        if (count <= 1)
            return 0;

        int index = UnityEngine.Random.Range(0, count);

        if (lastIndex >= 0 && index == lastIndex)
            index = (index + UnityEngine.Random.Range(1, count)) % count;

        return index;
    }

    private void StopMusic()
    {
        if (_source == null)
            return;

        if (_source.isPlaying)
            _source.Stop();

        _source.clip = null;
    }

    private void LoadClips()
    {
        AudioClip[] allClips = Resources.LoadAll<AudioClip>(MusicResourcePath);
        List<AudioClip> menuClips = new List<AudioClip>();
        List<AudioClip> battleClips = new List<AudioClip>();

        foreach (AudioClip clip in allClips)
        {
            if (clip == null)
                continue;

            if (clip.name.IndexOf(MenuTrackMarker, StringComparison.OrdinalIgnoreCase) >= 0)
                menuClips.Add(clip);
            else if (clip.name.IndexOf(BattleTrackMarker, StringComparison.OrdinalIgnoreCase) >= 0)
                battleClips.Add(clip);
        }

        menuClips.Sort((left, right) => string.CompareOrdinal(left.name, right.name));
        battleClips.Sort((left, right) => string.CompareOrdinal(left.name, right.name));

        _menuClips = menuClips.ToArray();
        _battleClips = battleClips.ToArray();

        if (_menuClips.Length == 0)
            Debug.LogWarning($"[{nameof(MusicPlayer)}] Не найдены треки меню в Resources/{MusicResourcePath}.", this);

        if (_battleClips.Length == 0)
            Debug.LogWarning($"[{nameof(MusicPlayer)}] Не найдены боевые треки в Resources/{MusicResourcePath}.", this);
    }
}
