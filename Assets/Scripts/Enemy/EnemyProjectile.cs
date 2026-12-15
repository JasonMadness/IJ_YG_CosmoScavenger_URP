using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    private const float SpawnIgnoreSeconds = 0.15f;

    [SerializeField] private float _speed = 9f;
    [SerializeField] private float _lifetime = 4f;
    [SerializeField] private Rigidbody _rigidbody;

    private float _baseSpeed;
    private float _damage;
    private float _releaseTime;
    private float _ignoreUntil;
    private EnemyProjectilePool _pool;
    private bool _isReleased;

    private void Awake()
    {
        _baseSpeed = _speed;
    }

    private void OnEnable()
    {
        _isReleased = false;

        if (_rigidbody != null)
            _rigidbody.velocity = Vector3.zero;
    }

    public void Launch(Vector3 position, Vector3 direction, float damage, float speed, EnemyProjectilePool pool)
    {
        _pool = pool;
        _damage = damage;
        _speed = speed > 0f ? speed : _baseSpeed;
        _isReleased = false;
        _ignoreUntil = Time.time + SpawnIgnoreSeconds;
        _releaseTime = Time.time + _lifetime;

        transform.SetPositionAndRotation(position, Quaternion.LookRotation(direction, Vector3.up));

        if (_rigidbody != null)
            _rigidbody.velocity = direction * _speed;
    }

    private void FixedUpdate()
    {
        if (_isReleased)
            return;

        if (Time.time >= _releaseTime)
        {
            Release();
            return;
        }

        if (_rigidbody != null)
            _rigidbody.velocity = transform.forward * _speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isReleased || Time.time < _ignoreUntil)
            return;

        // Снаряды врагов не задевают других врагов и самого стрелка.
        if (other.GetComponentInParent<Enemy>() != null)
            return;

        Player player = other.GetComponentInParent<Player>();

        if (player != null)
        {
            Health health = player.GetComponent<Health>();

            if (health != null)
                health.TakeDamage(_damage);
        }

        Release();
    }

    private void Release()
    {
        if (_isReleased)
            return;

        _isReleased = true;

        if (_rigidbody != null)
            _rigidbody.velocity = Vector3.zero;

        if (_pool != null)
            _pool.Release(this);
        else
            Destroy(gameObject);
    }
}
