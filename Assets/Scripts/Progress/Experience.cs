using System;
using UnityEngine;

public class Experience : MonoBehaviour
{
    [SerializeField] private int _initialLevel = 1;
    [SerializeField] private int _baseRequirement = 30;
    [SerializeField] private int _requirementIncrease = 20;

    private LevelTrack _track;

    public int Level => _track.Level;

    public int CurrentExperience => _track.CurrentExperience;

    public int RequiredExperience => _track.RequiredExperience;

    public float Progress => _track.Progress;

    public event Action Changed;

    public event Action LevelIncreased;

    private void Awake()
    {
        _track = new LevelTrack(_initialLevel, _baseRequirement, _requirementIncrease);
        _track.LevelIncreased += OnLevelIncreased;
    }

    private void OnDestroy()
    {
        if (_track != null)
            _track.LevelIncreased -= OnLevelIncreased;
    }

    public void Add(int amount)
    {
        if (amount <= 0)
            return;

        _track.Add(amount);
        Changed?.Invoke();
    }

    private void OnLevelIncreased()
    {
        LevelIncreased?.Invoke();
    }
}
