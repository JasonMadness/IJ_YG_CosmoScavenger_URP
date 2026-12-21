using System;
using UnityEngine;

public class PlayerFollower : MonoBehaviour
{
    private const float MinShakeDuration = 0.0001f;
    private const float Half = 0.5f;
    private const float Double = 2f;
    private const float ShakeFrequency = 34f;
    private const float ShakeSeedOffset = 17.3f;
    private const float ShakeHorizontalFactor = 2f;
    private const float ShakeVerticalFactor = 0.45f;
    private const float ShakeDepthFactor = 0.7f;

    [SerializeField] private Player _target;
    [SerializeField] private Vector3 _offset;

    private float _shakeAmplitude;
    private float _shakeDuration;
    private float _shakeRemaining;
    private float _shakeSeed;

    public static PlayerFollower Instance { get; private set; }

    public Vector3 FocusPosition => _target != null ? _target.transform.position : transform.position;

    private void Awake()
    {
        Instance = this;
        _shakeSeed = UnityEngine.Random.value * ShakeSeedOffset;
    }

    private void Start()
    {
        if (_target == null)
            throw new NullReferenceException(nameof(_target));
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void LateUpdate()
    {
        Vector3 position = _target.transform.position + _offset;

        if (_shakeRemaining > 0f)
        {
            _shakeRemaining -= Time.deltaTime;
            float falloff = Mathf.Clamp01(_shakeRemaining / Mathf.Max(MinShakeDuration, _shakeDuration));
            float amplitude = _shakeAmplitude * falloff;
            float time = Time.time * ShakeFrequency;
            float x = (Mathf.PerlinNoise(_shakeSeed, time) - Half) * ShakeHorizontalFactor * amplitude;
            float y = (Mathf.PerlinNoise(_shakeSeed + ShakeSeedOffset, time) - Half) * ShakeVerticalFactor * amplitude;
            float z = (Mathf.PerlinNoise(_shakeSeed + ShakeSeedOffset * Double, time) - Half) * ShakeDepthFactor * amplitude;
            position += new Vector3(x, y, z);

            if (_shakeRemaining <= 0f)
            {
                _shakeRemaining = 0f;
                _shakeAmplitude = 0f;
                _shakeDuration = 0f;
            }
        }

        transform.position = position;
    }

    public void AddShake(float amplitude, float duration)
    {
        if (amplitude <= 0f || duration <= 0f)
            return;

        float currentStrength = _shakeRemaining > 0f
            ? _shakeAmplitude * Mathf.Clamp01(_shakeRemaining / Mathf.Max(MinShakeDuration, _shakeDuration))
            : 0f;

        if (amplitude < currentStrength)
            return;

        _shakeAmplitude = amplitude;
        _shakeDuration = duration;
        _shakeRemaining = duration;
    }
}
