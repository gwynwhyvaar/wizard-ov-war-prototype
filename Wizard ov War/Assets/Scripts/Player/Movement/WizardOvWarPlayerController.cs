using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class WizardOvWarPlayerController : MonoBehaviour
{
    private Vector2 _input;
    private CharacterController _characterController;
    private Vector3 _direction;

    [SerializeField] private float _speed;
    [SerializeField] private float _smoothTime = 0.05f;
    [SerializeField] private float _gravityMultiplier = 3.0f;
    [SerializeField] private float _jumpPower;

    [SerializeField] private int _maxNumberOfJumps = 2;
    [SerializeField] private Movement _movement;

    private float _currentVelocity;
    private float _velocity;

    private int _numberOfJumps;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        ApplyGravity();
        ApplyRotation();
        ApplyMovement();
    }

    public void Move(InputAction.CallbackContext context)
    {
        _input = context.ReadValue<Vector2>();
        _direction = new Vector3(_input.x, 0.0f, _input.y);
    }

    private void ApplyRotation()
    {
        if (_input.sqrMagnitude == 0) return;

        var targetAngle = Mathf.Atan2(_direction.x, _direction.z) * Mathf.Rad2Deg;
        var angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _currentVelocity, _smoothTime);
        // rotation ...
        transform.rotation = Quaternion.Euler(0.0f, angle, 0.0f);
    }

    private void ApplyMovement()
    {
        var targetSpeed = _movement.IsRunning ? _movement.speed * _movement.multiplier : _movement.speed;
        _movement.CurrentSpeed =
            Mathf.MoveTowards(_movement.CurrentSpeed, targetSpeed, _movement.acceleration * Time.deltaTime);
        _characterController.Move(_direction * _movement.CurrentSpeed * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        if (IsGrounded() && _velocity < 0.0f)
            _velocity = -1.0f;
        else
            _velocity += PlayerConstants.GRAVITY * _gravityMultiplier * Time.deltaTime;
        _direction.y = _velocity;
        // check if user's position is below a certain position
        if (transform.position.y < -900.0f)
            // you died screen
            SceneManager.LoadScene("GameOverScene");
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        if (!IsGrounded() && _numberOfJumps >= _maxNumberOfJumps) return;
        if (_numberOfJumps == 0) StartCoroutine(WaitForLanding());

        _numberOfJumps++;
        // _velocity = _jumpPower;
        _velocity = _jumpPower / _numberOfJumps;
    }

    public void Run(InputAction.CallbackContext context)
    {
        _movement.IsRunning = context.started || context.performed;
    }

    private IEnumerator WaitForLanding()
    {
        yield return new WaitUntil(() => !IsGrounded());
        yield return new WaitUntil(IsGrounded);

        _numberOfJumps = 0;
    }

    private bool IsGrounded()
    {
        return _characterController.isGrounded;
    }
}

[Serializable]
public struct Movement
{
    public float speed;
    public float multiplier;
    public float acceleration;

    [HideInInspector] public bool IsRunning { get; set; }
    [HideInInspector] public float CurrentSpeed { get; set; }
}