using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private Rigidbody _rigidbody;

    private readonly HashSet<Enemy> _hitEnemies = new();

    private float _damage;
    private float _damageRoll01;
    private int _pierceRemaining;
    private ProjectilePool _pool;
    private bool _isReleased;

    private void FixedUpdate()
    {
        _rigidbody.velocity = transform.forward * _speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isReleased)
            return;

        if (other.GetComponentInParent<Player>() != null)
            return;

        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null)
        {
            if (_hitEnemies.Add(enemy) == false)
                return;

            Vector3 damageNumberPosition = enemy.GetDamageNumberPosition();
            enemy.TakeDamage(_damage);
            DamageNumberSpawner.Show(damageNumberPosition, _damage, _damageRoll01);

            if (_pierceRemaining > 0)
            {
                _pierceRemaining--;
                return;
            }
        }

        Release();
    }

    public void Initialize(ProjectilePool pool)
    {
        _pool = pool;
        _isReleased = false;
        _hitEnemies.Clear();
        _pierceRemaining = 0;
    }

    public void SetDamage(float damage, float damageRoll01)
    {
        _damage = damage;
        _damageRoll01 = damageRoll01;
    }

    public void SetSpeed(float speed)
    {
        if (speed > 0f)
            _speed = speed;
    }

    public void SetPierce(int pierce)
    {
        _pierceRemaining = Mathf.Max(0, pierce);
    }

    private void Release()
    {
        if (_isReleased)
            return;

        _isReleased = true;

        if (_pool == null)
            Destroy(gameObject);
        else
            _pool.Release(this);
    }
}
