using UnityEngine;

public sealed class ArenaFloorBiomeView : MonoBehaviour
{
    private const int BiomeCount = 5;

    [Header("Пол арены")]
    [SerializeField] private Renderer _floorRenderer;

    [Header("Материалы биомов (по 10 уровней на биом)")]
    [SerializeField] private Material[] _biomeMaterials = new Material[BiomeCount];

    private void Awake()
    {
        Apply();
    }

    private void Apply()
    {
        if (_floorRenderer == null)
            _floorRenderer = GetComponent<Renderer>();

        if (_floorRenderer == null || _biomeMaterials == null || _biomeMaterials.Length == 0)
            return;

        int levelsPerBiome = Mathf.Max(1, StoryModeSession.TotalLevels / BiomeCount);
        int level = StoryModeSession.ClampLevel(StoryModeSession.SelectedLevel);
        int biomeIndex = Mathf.Clamp((level - StoryModeSession.FirstLevel) / levelsPerBiome, 0, _biomeMaterials.Length - 1);

        Material material = _biomeMaterials[biomeIndex];

        if (material != null)
            _floorRenderer.sharedMaterial = material;
    }
}
