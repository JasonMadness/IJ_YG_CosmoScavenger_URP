using UnityEngine;

public class ProjectilePool : Pool<Projectile>
{
    [SerializeField] private ProjectileFactory _factory;

    public override Projectile Get()
    {
        Projectile projectile = base.Get();
        projectile.Initialize(this);
        return projectile;
    }

    protected override Projectile CreateInstance()
    {
        return _factory.Create(transform);
    }
}
