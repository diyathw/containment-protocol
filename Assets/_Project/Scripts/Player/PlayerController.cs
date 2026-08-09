using ContainmentProtocol.Core;
using UnityEngine;

namespace ContainmentProtocol.Player
{

[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public sealed class PlayerController : MonoBehaviour
{
    private const float Gravity = -24f;

    [Header("References")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private Animator _animator;

    private CharacterController _characterController;
    private GameStateController _gameState;
    private float _moveSpeed;
    private float _rotationSpeed;
    private float _verticalSpeed;

    public void Initialize(MatchConfigSO config, GameStateController gameState, Transform cameraTransform)
    {
        _characterController = GetComponent<CharacterController>();
        _gameState = gameState;
        _cameraTransform = cameraTransform;
        _animator = GetComponentInChildren<Animator>();
        _moveSpeed = config.MoveSpeed;
        _rotationSpeed = config.RotationSpeed;
    }

    private void Update()
    {
        if (_characterController == null || _gameState == null || _gameState.CurrentState != GameState.Active)
        {
            return;
        }

        Vector2 input = new(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 cameraForward = Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized;
        Vector3 cameraRight = Vector3.ProjectOnPlane(_cameraTransform.right, Vector3.up).normalized;
        Vector3 movement = cameraRight * input.x + cameraForward * input.y;
        if (_animator != null)
        {
            _animator.SetFloat("Speed", input.magnitude, 0.12f, Time.deltaTime);
        }

        if (movement.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }

        _verticalSpeed = _characterController.isGrounded ? -2f : _verticalSpeed + Gravity * Time.deltaTime;
        Vector3 velocity = movement * _moveSpeed + Vector3.up * _verticalSpeed;
        _characterController.Move(velocity * Time.deltaTime);
    }
}

}
