using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class VfxAssets
{
    private const int SoftDotSize = 64;
    private const int StarSize = 128;
    private const int RingSize = 128;
    private const int DiscSize = 128;
    private const int PuffSize = 128;
    private const int BeamSize = 32;
    private const float Half = 0.5f;
    private const float Full = 1f;
    private const float Double = 2f;
    private const float SizeOffset = 0.5f;
    private const float SoftDotPower = 2.2f;
    private const float StarCoreFalloff = 1.4f;
    private const float StarCorePower = 2.6f;
    private const float StarRayWidth = 12f;
    private const float StarRayPower = 1.8f;
    private const float StarEdgeFalloff = 1.2f;
    private const float RingCenter = 0.72f;
    private const float RingWidth = 0.11f;
    private const float RingInnerGlow = 0.18f;
    private const float DiscEdgeSoftness = 0.08f;
    private const float DiscCenterAlpha = 0.18f;
    private const float DiscEdgeAlpha = 0.82f;
    private const float PuffEdgePower = 1.35f;
    private const float PuffNoiseFrequency = 9f;
    private const float PuffNoiseBias = 0.55f;
    private const float PuffNoiseAmplitude = 0.45f;
    private const float BeamPower = 1.6f;
    private const float BeamCoreAlpha = 0.65f;
    private const float BeamEdgeAlpha = 0.35f;
    private const int SectorMinHalfAngle = 1;
    private const int SectorMaxHalfAngle = 180;
    private const int SectorMinSegments = 6;
    private const int SectorMaxSegments = 48;
    private const float SectorCenterAlpha = 0.12f;
    private const float SectorFullCircleDegrees = 360f;
    private const float PrewarmHalfAngle = 45f;

    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly Dictionary<int, Mesh> SectorMeshes = new();
    private static readonly MaterialPropertyBlock Block = new();

    private static Mesh _billboardQuad;
    private static Mesh _groundQuad;
    private static Texture2D _softDotTexture;
    private static Texture2D _starTexture;
    private static Texture2D _ringTexture;
    private static Texture2D _discTexture;
    private static Texture2D _puffTexture;
    private static Texture2D _beamTexture;
    private static Material _additiveSoftDot;
    private static Material _additiveStar;
    private static Material _additiveRing;
    private static Material _additiveDisc;
    private static Material _additiveWhite;
    private static Material _alphaPuff;
    private static Material _additiveBeam;

    public static Mesh BillboardQuad
    {
        get
        {
            if (_billboardQuad == null)
                _billboardQuad = CreateXYQuad();

            return _billboardQuad;
        }
    }

    public static Mesh GroundQuad
    {
        get
        {
            if (_groundQuad == null)
                _groundQuad = CreateXZQuad();

            return _groundQuad;
        }
    }

    public static Material AdditiveSoftDot
    {
        get
        {
            if (_additiveSoftDot == null)
                _additiveSoftDot = CreateMaterial("Vfx/VfxAdditive", "Sprites/Default", GetSoftDotTexture());

            return _additiveSoftDot;
        }
    }

    public static Material AdditiveStar
    {
        get
        {
            if (_additiveStar == null)
                _additiveStar = CreateMaterial("Vfx/VfxAdditive", "Sprites/Default", GetStarTexture());

            return _additiveStar;
        }
    }

    public static Material AdditiveRing
    {
        get
        {
            if (_additiveRing == null)
                _additiveRing = CreateMaterial("Vfx/VfxAdditive", "Sprites/Default", GetRingTexture());

            return _additiveRing;
        }
    }

    public static Material AdditiveDisc
    {
        get
        {
            if (_additiveDisc == null)
                _additiveDisc = CreateMaterial("Vfx/VfxAdditive", "Sprites/Default", GetDiscTexture());

            return _additiveDisc;
        }
    }

    public static Material AdditiveWhite
    {
        get
        {
            if (_additiveWhite == null)
                _additiveWhite = CreateMaterial("Vfx/VfxAdditive", "Sprites/Default", Texture2D.whiteTexture);

            return _additiveWhite;
        }
    }

    public static Material AlphaPuff
    {
        get
        {
            if (_alphaPuff == null)
                _alphaPuff = CreateMaterial("Vfx/VfxAlpha", "Sprites/Default", GetPuffTexture());

            return _alphaPuff;
        }
    }

    public static Material AdditiveBeam
    {
        get
        {
            if (_additiveBeam == null)
                _additiveBeam = CreateMaterial("Vfx/VfxAdditive", "Sprites/Default", GetBeamTexture());

            return _additiveBeam;
        }
    }

    public static void Prewarm()
    {
        _ = BillboardQuad;
        _ = GroundQuad;
        _ = AdditiveSoftDot;
        _ = AdditiveStar;
        _ = AdditiveRing;
        _ = AdditiveDisc;
        _ = AdditiveWhite;
        _ = AdditiveBeam;
        _ = AlphaPuff;
        _ = GetSectorMesh(PrewarmHalfAngle);
    }

    public static void ApplyVfxColor(Renderer renderer, Color color)
    {
        if (renderer == null)
            return;

        Block.Clear();
        Block.SetColor(ColorId, color);
        renderer.SetPropertyBlock(Block);
    }

    public static void ApplyLitColor(Renderer renderer, Color baseColor, Color emissionColor)
    {
        if (renderer == null)
            return;

        Block.Clear();
        Block.SetColor(BaseColorId, baseColor);
        Block.SetColor(ColorId, baseColor);
        Block.SetColor(EmissionColorId, emissionColor);
        renderer.SetPropertyBlock(Block);
    }

    public static void ClearColor(Renderer renderer)
    {
        if (renderer == null)
            return;

        renderer.SetPropertyBlock(null);
    }

    public static Mesh GetSectorMesh(float halfAngleDegrees)
    {
        int halfAngle = Mathf.Clamp(Mathf.RoundToInt(halfAngleDegrees), SectorMinHalfAngle, SectorMaxHalfAngle);

        if (SectorMeshes.TryGetValue(halfAngle, out Mesh mesh))
            return mesh;

        mesh = CreateSectorMesh(halfAngle);
        SectorMeshes.Add(halfAngle, mesh);
        return mesh;
    }

    private static Texture2D GetSoftDotTexture()
    {
        if (_softDotTexture == null)
            _softDotTexture = CreateSoftDotTexture();

        return _softDotTexture;
    }

    private static Texture2D GetStarTexture()
    {
        if (_starTexture == null)
            _starTexture = CreateStarTexture();

        return _starTexture;
    }

    private static Texture2D GetRingTexture()
    {
        if (_ringTexture == null)
            _ringTexture = CreateRingTexture();

        return _ringTexture;
    }

    private static Texture2D GetDiscTexture()
    {
        if (_discTexture == null)
            _discTexture = CreateDiscTexture();

        return _discTexture;
    }

    private static Texture2D GetPuffTexture()
    {
        if (_puffTexture == null)
            _puffTexture = CreatePuffTexture();

        return _puffTexture;
    }

    private static Texture2D GetBeamTexture()
    {
        if (_beamTexture == null)
            _beamTexture = CreateBeamTexture();

        return _beamTexture;
    }

    private static Material CreateMaterial(string resourcePath, string fallbackShaderName, Texture2D texture)
    {
        Shader shader = Resources.Load<Shader>(resourcePath);

        if (shader == null)
            shader = Shader.Find(fallbackShaderName);

        Material material = new Material(shader);
        material.name = "VfxRuntimeMaterial";
        material.hideFlags = HideFlags.HideAndDontSave;
        material.mainTexture = texture;
        material.SetColor(ColorId, Color.white);
        return material;
    }

    private static Texture2D CreateTexture(int size)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        texture.hideFlags = HideFlags.HideAndDontSave;
        return texture;
    }

    private static Vector2 GetNormalizedPoint(int x, int y, int size)
    {
        float u = (x + SizeOffset) / size;
        float v = (y + SizeOffset) / size;
        return new Vector2(u * Double - Full, v * Double - Full);
    }

    private static Texture2D CreateSoftDotTexture()
    {
        Texture2D texture = CreateTexture(SoftDotSize);
        Color[] pixels = new Color[SoftDotSize * SoftDotSize];

        for (int y = 0; y < SoftDotSize; y++)
        {
            for (int x = 0; x < SoftDotSize; x++)
            {
                Vector2 point = GetNormalizedPoint(x, y, SoftDotSize);
                float radius = point.magnitude;
                float alpha = Mathf.Pow(Mathf.Clamp01(Full - radius), SoftDotPower);
                pixels[y * SoftDotSize + x] = new Color(Full, Full, Full, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(false);
        return texture;
    }

    private static Texture2D CreateStarTexture()
    {
        Texture2D texture = CreateTexture(StarSize);
        Color[] pixels = new Color[StarSize * StarSize];

        for (int y = 0; y < StarSize; y++)
        {
            for (int x = 0; x < StarSize; x++)
            {
                Vector2 point = GetNormalizedPoint(x, y, StarSize);
                float radius = point.magnitude;
                float core = Mathf.Pow(Mathf.Clamp01(Full - radius * StarCoreFalloff), StarCorePower);
                float horizontalRay = Mathf.Pow(Mathf.Clamp01(Full - Mathf.Abs(point.y) * StarRayWidth), StarRayPower)
                    * Mathf.Clamp01(Full - Mathf.Abs(point.x) * StarEdgeFalloff);
                float verticalRay = Mathf.Pow(Mathf.Clamp01(Full - Mathf.Abs(point.x) * StarRayWidth), StarRayPower)
                    * Mathf.Clamp01(Full - Mathf.Abs(point.y) * StarEdgeFalloff);
                float alpha = Mathf.Clamp01(core + Mathf.Max(horizontalRay, verticalRay));
                pixels[y * StarSize + x] = new Color(Full, Full, Full, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(false);
        return texture;
    }

    private static Texture2D CreateRingTexture()
    {
        Texture2D texture = CreateTexture(RingSize);
        Color[] pixels = new Color[RingSize * RingSize];

        for (int y = 0; y < RingSize; y++)
        {
            for (int x = 0; x < RingSize; x++)
            {
                Vector2 point = GetNormalizedPoint(x, y, RingSize);
                float radius = point.magnitude;
                float band = (radius - RingCenter) / RingWidth;
                float outer = Mathf.Exp(-band * band);
                float inner = Mathf.Exp(-Mathf.Pow((radius - RingCenter + RingWidth) / RingWidth, Double)) * RingInnerGlow;
                float edge = Mathf.Clamp01((Full - radius) / RingWidth);
                float alpha = Mathf.Clamp01((outer + inner) * edge);
                pixels[y * RingSize + x] = new Color(Full, Full, Full, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(false);
        return texture;
    }

    private static Texture2D CreateDiscTexture()
    {
        Texture2D texture = CreateTexture(DiscSize);
        Color[] pixels = new Color[DiscSize * DiscSize];

        for (int y = 0; y < DiscSize; y++)
        {
            for (int x = 0; x < DiscSize; x++)
            {
                Vector2 point = GetNormalizedPoint(x, y, DiscSize);
                float radius = point.magnitude;
                float edge = Mathf.Clamp01((Full - radius) / DiscEdgeSoftness);
                float fill = Mathf.Lerp(DiscCenterAlpha, DiscEdgeAlpha, radius * radius);
                float alpha = Mathf.Clamp01(edge * fill);
                pixels[y * DiscSize + x] = new Color(Full, Full, Full, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(false);
        return texture;
    }

    private static Texture2D CreatePuffTexture()
    {
        Texture2D texture = CreateTexture(PuffSize);
        Color[] pixels = new Color[PuffSize * PuffSize];

        for (int y = 0; y < PuffSize; y++)
        {
            for (int x = 0; x < PuffSize; x++)
            {
                Vector2 point = GetNormalizedPoint(x, y, PuffSize);
                float radius = point.magnitude;
                float mask = Mathf.Pow(Mathf.Clamp01(Full - radius), PuffEdgePower);
                float waveA = Mathf.Sin(point.x * PuffNoiseFrequency + point.y * PuffNoiseFrequency * Half) * Half + Half;
                float waveB = Mathf.Sin(point.y * PuffNoiseFrequency - point.x * PuffNoiseFrequency * Half) * Half + Half;
                float noise = PuffNoiseBias + PuffNoiseAmplitude * waveA * waveB;
                float alpha = Mathf.Clamp01(mask * noise);
                pixels[y * PuffSize + x] = new Color(Full, Full, Full, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(false);
        return texture;
    }

    private static Texture2D CreateBeamTexture()
    {
        Texture2D texture = CreateTexture(BeamSize);
        Color[] pixels = new Color[BeamSize * BeamSize];

        for (int y = 0; y < BeamSize; y++)
        {
            float normalizedY = (y + SizeOffset) / BeamSize;
            float distance = Mathf.Abs(normalizedY * Double - Full);
            float band = Mathf.Pow(Mathf.Clamp01(Full - distance), BeamPower);
            float alpha = Mathf.Lerp(BeamEdgeAlpha, BeamCoreAlpha, band);

            for (int x = 0; x < BeamSize; x++)
                pixels[y * BeamSize + x] = new Color(Full, Full, Full, alpha);
        }

        texture.SetPixels(pixels);
        texture.Apply(false);
        return texture;
    }

    private static Mesh CreateXYQuad()
    {
        Mesh mesh = new Mesh();
        mesh.name = "VfxBillboardQuad";
        mesh.hideFlags = HideFlags.HideAndDontSave;
        mesh.vertices = new[]
        {
            new Vector3(-Half, -Half, 0f),
            new Vector3(Half, -Half, 0f),
            new Vector3(Half, Half, 0f),
            new Vector3(-Half, Half, 0f)
        };
        mesh.uv = new[]
        {
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(1f, 1f),
            new Vector2(0f, 1f)
        };
        mesh.colors = new[] { Color.white, Color.white, Color.white, Color.white };
        mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh CreateXZQuad()
    {
        Mesh mesh = new Mesh();
        mesh.name = "VfxGroundQuad";
        mesh.hideFlags = HideFlags.HideAndDontSave;
        mesh.vertices = new[]
        {
            new Vector3(-Half, 0f, -Half),
            new Vector3(Half, 0f, -Half),
            new Vector3(Half, 0f, Half),
            new Vector3(-Half, 0f, Half)
        };
        mesh.uv = new[]
        {
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(1f, 1f),
            new Vector2(0f, 1f)
        };
        mesh.colors = new[] { Color.white, Color.white, Color.white, Color.white };
        mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh CreateSectorMesh(int halfAngleDegrees)
    {
        int segments = Mathf.Clamp(Mathf.CeilToInt(SectorMaxSegments * (halfAngleDegrees * Double / SectorFullCircleDegrees)), SectorMinSegments, SectorMaxSegments);
        Vector3[] vertices = new Vector3[segments + 2];
        Color[] colors = new Color[segments + 2];
        Vector2[] uvs = new Vector2[segments + 2];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero;
        colors[0] = new Color(Full, Full, Full, SectorCenterAlpha);
        uvs[0] = new Vector2(Half, Half);

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            float angle = Mathf.Lerp(-halfAngleDegrees, halfAngleDegrees, t) * Mathf.Deg2Rad;
            Vector3 direction = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
            vertices[i + 1] = direction;
            colors[i + 1] = new Color(Full, Full, Full, Full);
            uvs[i + 1] = new Vector2(t, Full);
        }

        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 2;
            triangles[i * 3 + 2] = i + 1;
        }

        Mesh mesh = new Mesh();
        mesh.name = "VfxSector";
        mesh.hideFlags = HideFlags.HideAndDontSave;
        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }
}
