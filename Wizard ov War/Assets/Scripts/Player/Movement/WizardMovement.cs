using UnityEngine;

public class WizardMovement : MonoBehaviour
{
    /*
    [SerializeField] float _turnSmoothTime = 0.1f;
    [SerializeField] float _movementSpeed = 6.0f;

    [SerializeField] CharacterController _playerCharacterController;
    [SerializeField] Transform _camera;

    float _turnSmoothVelocity;
    void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + _camera.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, _turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            _playerCharacterController.Move(moveDirection.normalized * _movementSpeed * Time.deltaTime);
        }
    }*/
    [SerializeField] private CharacterController _characterController;

    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _rotationSpeed = 180f;

    private Vector3 _rotation;

    private void HandleMovement()
    {
        _rotation = new Vector3(0,
            Input.GetAxisRaw(PlayerConstants.HORIZONTAL_AXIS_BUTTON_NAME) * _rotationSpeed * Time.deltaTime, 0);
        var move = new Vector3(Input.GetAxisRaw(PlayerConstants.STRAFE_AXIS_BUTTON_NAME) * Time.deltaTime, 0,
            Input.GetAxisRaw(PlayerConstants.VERTICAL_AXIS_BUTTON_NAME) * Time.deltaTime);
        move = transform.TransformDirection(move);

        _characterController.Move(move * _speed);
        transform.Rotate(_rotation);
    }

    private void Update()
    {
        HandleMovement();
    }
}