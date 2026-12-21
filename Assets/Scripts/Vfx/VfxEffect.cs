using UnityEngine;
using UnityEngine.Rendering;

public sealed class VfxEffect : MonoBehaviour
{
    private const float MinDuration = 0.001f;

    private MeshFilter _meshFilter;
    private MeshRenderer _meshRenderer;
    private VfxSpriteConfig _config;
    private float _elapsed;
    private bool _running;

    public void Initialize()
    {
        if (_meshFilter == null)
            _meshFilter = gameObject.AddComponent<MeshFilter>();

        if (_meshRenderer == null)
        {
            _meshRenderer = gameObject.AddComponent<MeshRenderer>();
            _meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            _meshRenderer.receiveShadows = false;
            _meshRenderer.lightProbeUsage = LightProbeUsage.Off;
            _meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }
    }

    public void Play(VfxSpriteConfig config)
    {
        Initialize();

        _config = config;
        _elapsed = 0f;
        _running = true;

        gameObject.SetActive(true);
        transform.position = config.Position;
        _meshFilter.sharedMesh = config.Mesh;
        _meshRenderer.sharedMaterial = config.Material;
        Apply(0f);
    }

    public bool Advance(float deltaTime)
    {
        if (_running == false)
            return false;

        _elapsed += deltaTime;
        float duration = Mathf.Max(MinDuration, _config.Duration);
        float progress = Mathf.Clamp01(_elapsed / duration);
        Apply(progress);

        if (_elapsed >= duration)
        {
            _running = false;
            return false;
        }

        return true;
    }

    public void Stop()
    {
        _running = false;
    }

    private void Apply(float progress)
    {
        float eased = 1f - (1f - progress) * (1f - progress);
        float pulse = 1f + _config.PulseAmplitude * Mathf.Sin(_elapsed * _config.PulseFrequency);
        float size = Mathf.Lerp(_config.StartSize, _config.EndSize, eased);

        if (_config.Kind == VfxSpriteKind.BillboardFlash || _config.Kind == VfxSpriteKind.BillboardPuff)
        {
            Camera camera = Camera.main;

            if (camera != null)
                transform.rotation = camera.transform.rotation * Quaternion.Euler(0f, 0f, _config.Angle + _config.Spin * _elapsed);

            transform.localScale = Vector3.one * size;
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, _config.Angle, 0f);
            transform.localScale = new Vector3(size, 1f, size);
        }

        float alpha = Mathf.Clamp01(Mathf.Lerp(_config.StartAlpha, _config.EndAlpha, progress) * pulse) * _config.Color.a;
        Color color = new Color(_config.Color.r, _config.Color.g, _config.Color.b, alpha);
        VfxAssets.ApplyVfxColor(_meshRenderer, color);
    }
}
