using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private static readonly int SaluteHash = Animator.StringToHash("Salute");
    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    [SerializeField] private InputActionReference _moveActionReference;
    [SerializeField] private InputActionReference _jumpActionReference;
    [SerializeField] private InputActionReference _saluteActionReference;
    [SerializeField, Min(0f)] private float _moveSpeed = 5f;
    [SerializeField, Min(0f)] private float _jumpHeight = 1.5f;
    [SerializeField, Min(0f)] private float _rotationSpeed = 720f;
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private Animator _animator;

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _saluteAction;
    private float _verticalVelocity;

    private void OnEnable()
    {
        _moveAction = _moveActionReference.action;
        _jumpAction = _jumpActionReference.action;
        _saluteAction = _saluteActionReference.action;

        _moveAction.Enable();
        _jumpAction.Enable();
        _saluteAction.Enable();
    }

    private void OnDisable()
    {
        _moveAction.Disable();
        _jumpAction.Disable();
        _saluteAction.Disable();

        _animator.SetBool(IsWalkingHash, false);
    }

    private void Update()
    {
        var input = Vector2.ClampMagnitude(_moveAction.ReadValue<Vector2>(), 1f);
        var isMoving = input.sqrMagnitude > 0f;
        var isGrounded = _characterController.isGrounded;
        var shouldJump = isGrounded && _jumpAction.WasPressedThisFrame();
        var salutePressed = _saluteAction.WasPressedThisFrame();

        if (isMoving || shouldJump)
        {
            _animator.ResetTrigger(SaluteHash);
        }
        else if (isGrounded && salutePressed)
        {
            _animator.SetTrigger(SaluteHash);
        }

        if (isMoving)
        {
            var moveDirection = new Vector3(input.x, 0f, input.y);
            var targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }

        if (isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }

        if (shouldJump)
        {
            _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * Physics.gravity.y);
            _animator.SetTrigger(JumpHash);
        }

        _verticalVelocity += Physics.gravity.y * Time.deltaTime;

        var velocity = new Vector3(input.x * _moveSpeed, _verticalVelocity, input.y * _moveSpeed);

        _characterController.Move(velocity * Time.deltaTime);

        isGrounded = _characterController.isGrounded;
        _animator.SetBool(IsGroundedHash, isGrounded);
        _animator.SetBool(IsWalkingHash, isMoving && isGrounded);
    }
}