public sealed class EnemyWaveScale
{
    private const float DefaultMultiplier = 1f;

    public static readonly EnemyWaveScale Neutral = new EnemyWaveScale(
        DefaultMultiplier,
        DefaultMultiplier,
        DefaultMultiplier,
        DefaultMultiplier,
        DefaultMultiplier);

    private readonly float _health;
    private readonly float _damage;
    private readonly float _speed;
    private readonly float _attackSpeed;
    private readonly float _experience;

    public EnemyWaveScale(float health, float damage, float speed, float attackSpeed, float experience)
    {
        _health = health <= 0f ? DefaultMultiplier : health;
        _damage = damage <= 0f ? DefaultMultiplier : damage;
        _speed = speed <= 0f ? DefaultMultiplier : speed;
        _attackSpeed = attackSpeed <= 0f ? DefaultMultiplier : attackSpeed;
        _experience = experience <= 0f ? DefaultMultiplier : experience;
    }

    public float Health => _health;

    public float Damage => _damage;

    public float Speed => _speed;

    public float AttackSpeed => _attackSpeed;

    public float Experience => _experience;
}
