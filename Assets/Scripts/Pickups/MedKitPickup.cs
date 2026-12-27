using UnityEngine;

public sealed class MedKitPickup : MonoBehaviour
{
    public const float DefaultHealPercent = 0.1f;

    private const float GroundClearance = 0.25f;
    private const float HoverBobAmplitude = 0.1f;
    private const float HoverBobFrequency = 2.4f;
    private const float SpinSpeed = 70f;
    private const float PickupRadius = 1.15f;
    private const float PickupDelay = 0.25f;
    private const float DropStartOffset = 0.8f;
    private const float DropDuration = 0.35f;
    private const float DropEasePower = 3f;
    private const float MinVisualHeight = 0.2f;
    private const float FallbackVisualHeight = 1f;
    private const float MinHealPercent = 0.0001f;
    private const float HealVfxHeight = 0.9f;

    private Player _player;
    private Health _playerHealth;
    private float _healPercent = DefaultHealPercent;
    private Vector3 _groundPosition;
    private float _hoverY;
    private float _elapsed;
    private bool _collected;

    public static MedKitPickup Spawn(
        GameObject prefab,
        Vector3 groundPosition,
        Player player,
        Health playerHealth,
        float healPercent = DefaultHealPercent)
    {
        if (prefab == null)
        {
            Debug.LogWarning("[MedKit] Префаб аптечки не назначен.");
            return null;
        }

        if (player == null || playerHealth == null)
            return null;

        GameObject pickupObject = new GameObject(nameof(MedKitPickup));
        pickupObject.transform.position = groundPosition;

        MedKitPickup pickup = pickupObject.AddComponent<MedKitPickup>();
        pickup.Initialize(prefab, groundPosition, player, playerHealth, healPercent);
        return pickup;
    }

    private void Initialize(
        GameObject prefab,
        Vector3 groundPosition,
        Player player,
        Health playerHealth,
        float healPercent)
    {
        _player = player;
        _playerHealth = playerHealth;
        _healPercent = healPercent > MinHealPercent ? healPercent : DefaultHealPercent;
        _groundPosition = groundPosition;

        GameObject model = Instantiate(prefab, transform, false);
        model.name = prefab.name;

        float visualHeight = CenterModel(model);
        float hoverY = groundPosition.y + GroundClearance + visualHeight * 0.5f + HoverBobAmplitude;
        _hoverY = hoverY;
        UpdateVisual();
        VfxSpawner.MedKitDrop(new Vector3(groundPosition.x, groundPosition.y, groundPosition.z));
    }

    private float CenterModel(GameObject model)
    {
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
        bool hasBounds = false;
        Bounds bounds = new Bounds();

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];

            if (renderer == null)
                continue;

            if (hasBounds == false)
            {
                bounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        if (hasBounds == false)
            return FallbackVisualHeight;

        Vector3 offset = bounds.center - transform.position;
        model.transform.position -= offset;

        return Mathf.Max(MinVisualHeight, bounds.size.y);
    }

    private void Update()
    {
        if (_collected)
            return;

        _elapsed += Time.deltaTime;
        UpdateVisual();

        if (_elapsed < PickupDelay || _player == null || _playerHealth == null)
            return;

        if (_playerHealth.CurrentHealth <= 0f)
            return;

        if (_playerHealth.CurrentHealth >= _playerHealth.MaxHealth)
            return;

        if (IsPlayerInRange() == false)
            return;

        Collect();
    }

    private void UpdateVisual()
    {
        float dropProgress = Mathf.Clamp01(_elapsed / DropDuration);
        float easedDrop = 1f - Mathf.Pow(1f - dropProgress, DropEasePower);
        float dropOffset = Mathf.Lerp(DropStartOffset, 0f, easedDrop);
        float bob = Mathf.Sin(_elapsed * HoverBobFrequency) * HoverBobAmplitude * dropProgress;

        Vector3 position = _groundPosition;
        position.y = _hoverY + dropOffset + bob;
        transform.position = position;
        transform.rotation = Quaternion.Euler(0f, Mathf.Repeat(_elapsed * SpinSpeed, 360f), 0f);
    }

    private bool IsPlayerInRange()
    {
        Vector3 delta = _player.transform.position - transform.position;
        delta.y = 0f;
        return delta.sqrMagnitude <= PickupRadius * PickupRadius;
    }

    private void Collect()
    {
        _collected = true;
        float healed = _playerHealth.HealPercent(_healPercent);

        if (healed <= 0f)
        {
            _collected = false;
            return;
        }

        Vector3 playerPosition = _player.transform.position;
        Vector3 effectPosition = new Vector3(playerPosition.x, playerPosition.y + HealVfxHeight, playerPosition.z);
        VfxSpawner.MedKitCollected(effectPosition);
        Destroy(gameObject);
    }
}
