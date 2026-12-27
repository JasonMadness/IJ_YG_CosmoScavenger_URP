using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private static readonly int XHash = Animator.StringToHash("X");
    private static readonly int YHash = Animator.StringToHash("Y");
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AimingHash = Animator.StringToHash("Aiming");

    [SerializeField] private Animator _animator;
    [SerializeField] private PlayerMover _mover;
    [SerializeField] private PlayerShooter _playerShooter;
    [SerializeField] private float _dampTime = 0.1f;

    private void LateUpdate()
    {
        _animator.SetFloat(SpeedHash, _mover.MoveMagnitude, _dampTime, Time.deltaTime);

        Vector2 movement = _mover.MoveDirection * _mover.MoveMagnitude;
        Vector3 worldMoveDirection = new Vector3(movement.x, 0f, movement.y);
        Vector3 localMoveDirection = _animator.transform.InverseTransformDirection(worldMoveDirection);

        _animator.SetFloat(XHash, localMoveDirection.x, _dampTime, Time.deltaTime);
        _animator.SetFloat(YHash, localMoveDirection.z, _dampTime, Time.deltaTime);

        bool isAiming = _playerShooter != null
            && (_playerShooter.IsAiming || _playerShooter.HasAutoTarget);
        _animator.SetBool(AimingHash, isAiming);
    }
}
