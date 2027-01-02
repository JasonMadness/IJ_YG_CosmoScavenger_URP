using UnityEngine;

public class ProjectileFactory : MonoBehaviour
{
    [SerializeField] private Projectile _projectilePrefab;

    public Projectile Create(Transform parent)
    {
        return Instantiate(_projectilePrefab, parent);
    }
}
