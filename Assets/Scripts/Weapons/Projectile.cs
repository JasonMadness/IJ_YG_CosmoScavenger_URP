using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private Rigidbody _rigidbody;

    private float _damage;
    private float _damageRoll01;
    private ProjectilePool _pool;
    private bool _isReleased;

    public void Initialize(ProjectilePool pool)
    {
        _pool = pool;
        _isReleased = false;
    }

    public void SetDamage(float damage, float damageRoll01)
    {
        _damage = damage;
        _damageRoll01 = damageRoll01;
    }

    private void FixedUpdate()
    {
        _rigidbody.velocity = transform.forward * _speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Enemy enemy))
        {
            Vector3 damageNumberPosition = enemy.GetDamageNumberPosition();
            enemy.TakeDamage(_damage);
            DamageNumberSpawner.Show(damageNumberPosition, _damage, _damageRoll01);
        }

        if (_pool == null)
            Destroy(gameObject);

        if (_isReleased)
            return;

        _isReleased = true;
        _pool.Release(this);
    }
}
