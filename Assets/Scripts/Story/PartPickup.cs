using System;
using UnityEngine;

public sealed class PartPickup : MonoBehaviour
{
    private const float DropStartHeight = 2.2f;
    private const float DropDuration = 0.55f;
    private const float HoverHeight = 1.15f;
    private const float BobAmplitude = 0.14f;
    private const float BobFrequency = 2.8f;
    private const float HoverPulseFrequency = 1.4f;
    private const float HoverPulseFactor = 0.5f;
    private const float StarSize = 1.5f;
    private const float DotSize = 2.4f;
    private const float RingDiameterScale = 3.2f;
    private const float RingPulseAmplitude = 0.08f;
    private const float RingPulseFrequency = 3f;
    private const float CollectDuration = 0.65f;
    private const float MinCollectDuration = 0.01f;
    private const float MinScale = 0.2f;
    private const int PartSortingOrder = 10;
    private const float GroundOffset = 0.08f;
    private const float WhiteMix = 0.35f;
    private const float EasePower = 3f;

    private static readonly Color PartColor = VfxSpawner.PartColor;
    private static readonly Color PartBrightColor = Color.Lerp(PartColor, Color.white, WhiteMix);

    private Transform _billboard;
    private GameObject _ringObject;
    private Transform _ringTransform;
    private Vector3 _hoverOrigin;
    private float _elapsed;
    private float _collectElapsed;
    private float _collectDuration;
    private Vector3 _collectStart;
    private Vector3 _collectTarget;
    private Action _onCollected;
    private bool _collecting;
    private Camera _camera;

    public bool IsCollecting => _collecting;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void LateUpdate()
    {
        if (_billboard == null)
            return;

        if (_camera == null)
            _camera = Camera.main;

        if (_camera != null)
            _billboard.rotation = _camera.transform.rotation;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;

        if (_collecting)
        {
            TickCollect();
            return;
        }

        TickIdle();
    }

    private void OnDestroy()
    {
        if (_ringObject != null)
            Destroy(_ringObject);
    }

    public static PartPickup Spawn(Vector3 groundPosition)
    {
        Vector3 start = new Vector3(groundPosition.x, groundPosition.y + DropStartHeight, groundPosition.z);
        GameObject pickupObject = new GameObject(nameof(PartPickup));
        pickupObject.transform.position = start;
        PartPickup pickup = pickupObject.AddComponent<PartPickup>();
        pickup.Initialize(groundPosition);
        return pickup;
    }

    public void Collect(Vector3 target, Action onCollected)
    {
        if (_collecting)
            return;

        _collecting = true;
        _collectElapsed = 0f;
        _collectDuration = Mathf.Max(CollectDuration, MinCollectDuration);
        _collectStart = transform.position;
        _collectTarget = target;
        _onCollected = onCollected;
    }

    private static MeshRenderer CreateQuad(
        string objectName,
        Transform parent,
        Material material,
        Mesh mesh,
        float size,
        int sortingOrder,
        Color color)
    {
        GameObject quad = new GameObject(objectName);
        quad.transform.SetParent(parent, false);
        quad.transform.localScale = new Vector3(size, size, size);
        MeshFilter filter = quad.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer renderer = quad.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.sortingOrder = sortingOrder;
        VfxAssets.ApplyVfxColor(renderer, color);
        return renderer;
    }

    private void Initialize(Vector3 groundPosition)
    {
        _hoverOrigin = new Vector3(groundPosition.x, groundPosition.y + HoverHeight, groundPosition.z);
        _camera = Camera.main;

        _billboard = new GameObject("Billboard").transform;
        _billboard.SetParent(transform, false);
        CreateQuad("Star", _billboard, VfxAssets.AdditiveStar, VfxAssets.BillboardQuad, StarSize, PartSortingOrder, PartBrightColor);
        CreateQuad("Glow", _billboard, VfxAssets.AdditiveSoftDot, VfxAssets.BillboardQuad, DotSize, PartSortingOrder - 1, PartColor);

        _ringObject = new GameObject("GroundRing");
        _ringTransform = _ringObject.transform;
        _ringTransform.position = new Vector3(groundPosition.x, groundPosition.y + GroundOffset, groundPosition.z);
        _ringTransform.localScale = new Vector3(RingDiameterScale, 1f, RingDiameterScale);
        MeshFilter ringFilter = _ringObject.AddComponent<MeshFilter>();
        ringFilter.sharedMesh = VfxAssets.GroundQuad;
        MeshRenderer ringRenderer = _ringObject.AddComponent<MeshRenderer>();
        ringRenderer.sharedMaterial = VfxAssets.AdditiveRing;
        ringRenderer.sortingOrder = PartSortingOrder - 2;
        VfxAssets.ApplyVfxColor(ringRenderer, PartColor);

        if (_billboard != null)
            _billboard.localScale = Vector3.one * MinScale;

        VfxSpawner.PartDrop(groundPosition);
    }

    private void TickIdle()
    {
        float dropProgress = Mathf.Clamp01(_elapsed / DropDuration);
        float easedDrop = 1f - Mathf.Pow(1f - dropProgress, EasePower);
        float bob = Mathf.Sin(_elapsed * BobFrequency) * BobAmplitude * dropProgress;
        float hoverY = _hoverOrigin.y + bob;
        float startY = _hoverOrigin.y + DropStartHeight;
        transform.position = new Vector3(_hoverOrigin.x, Mathf.Lerp(startY, hoverY, easedDrop), _hoverOrigin.z);

        if (_billboard != null)
        {
            float hoverPulse = 1f + Mathf.Sin(_elapsed * HoverPulseFrequency) * RingPulseAmplitude * HoverPulseFactor;
            float scale = Mathf.Lerp(MinScale, 1f, easedDrop) * hoverPulse;
            _billboard.localScale = new Vector3(scale, scale, scale);
        }

        if (_ringTransform != null)
        {
            float pulse = 1f + Mathf.Sin(_elapsed * RingPulseFrequency) * RingPulseAmplitude;
            _ringTransform.localScale = new Vector3(RingDiameterScale * pulse, 1f, RingDiameterScale * pulse);
        }
    }

    private void TickCollect()
    {
        _collectElapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(_collectElapsed / _collectDuration);
        float eased = progress * progress;
        transform.position = Vector3.Lerp(_collectStart, _collectTarget, eased);

        if (_billboard != null)
        {
            float scale = Mathf.Lerp(1f, MinScale, progress);
            _billboard.localScale = new Vector3(scale, scale, scale);
        }

        if (progress < 1f)
            return;

        VfxSpawner.PartCollected(_collectTarget);

        Action callback = _onCollected;
        _onCollected = null;

        if (callback != null)
            callback();

        Destroy(gameObject);
    }
}
