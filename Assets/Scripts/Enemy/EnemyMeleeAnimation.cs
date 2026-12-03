using UnityEngine;

// Передаёт аниматору модели скорость перемещения и запускает анимацию атаки.
// Атаку сообщает EnemyMeleeAttack через событие TargetAttacked.
public class EnemyMeleeAnimation : MonoBehaviour
{
    private const string AttackParameter = "Attack";
    private const string SpeedParameter = "Speed";
    private const float MovementSpeedScale = 8f;

    [SerializeField] private Animator _animator;
    [SerializeField] private float _speedSmoothing = 12f;

    private bool _hasSpeedParameter;
    private bool _hasAttackParameter;
    private Vector3 _lastPosition;
    private float _smoothedSpeed;

    private void Awake()
    {
        if (_animator == null)
            _animator = GetComponentInChildren<Animator>(true);

        if (_animator == null)
            return;

        foreach (AnimatorControllerParameter parameter in _animator.parameters)
        {
            if (parameter.name == SpeedParameter)
                _hasSpeedParameter = true;
            else if (parameter.name == AttackParameter)
                _hasAttackParameter = true;
        }
    }

    private void OnEnable()
    {
        _smoothedSpeed = 0f;
        _lastPosition = transform.position;

        if (_animator != null && _hasSpeedParameter)
            _animator.SetFloat(SpeedParameter, 0f);
    }

    private void Update()
    {
        UpdateSpeed();
    }

    public void PlayAttack()
    {
        if (_animator == null || !_hasAttackParameter)
            return;

        _animator.SetTrigger(AttackParameter);
    }

    private void UpdateSpeed()
    {
        if (_animator == null || !_hasSpeedParameter)
            return;

        Vector3 delta = transform.position - _lastPosition;
        _lastPosition = transform.position;

        float flatDistance = new Vector2(delta.x, delta.z).magnitude;
        float instantSpeed = Time.deltaTime > 0f ? flatDistance / Time.deltaTime * MovementSpeedScale : 0f;
        _smoothedSpeed = Mathf.Lerp(_smoothedSpeed, instantSpeed, _speedSmoothing * Time.deltaTime);
        _animator.SetFloat(SpeedParameter, _smoothedSpeed);
    }
}
