using UnityEngine;

public class MovementScript : MonoBehaviour
{
    const string HORIZONTAL_INPUT_AXIS = "Horizontal";
    const string VERTICAL_INPUT_AXIS = "Vertical";
    const string JUMP_BUTTON_NAME = "Jump";

    CharacterController _characterController;
    Camera _camera;
    [SerializeField] float _speed = 5f; // used to control the speed of the player.
    [SerializeField] float _smoothRotationTime = -0.15f;

    // gravity code
    [Header("Gravity")]
    [SerializeField] float _gravity = 9.8f;
    [SerializeField] float _gravityMultiplier = 2;
    [SerializeField] float _groundedGravity = -0.5f;
    [SerializeField] float _jumpHeight = 3f;

    float _currentAngle;
    float _currentAngleVelocity;
    float _velocityY;

    private void Awake()
    {
        Debug.Log("In awake method");
        _characterController = GetComponent<CharacterController>();
        _camera = Camera.main;
        Debug.Log(_camera.name);
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        HandleGravityAndJump();
        HandleMovement();
    }
    void HandleMovement()
    {
        Vector3 movement = new Vector3(Input.GetAxisRaw(HORIZONTAL_INPUT_AXIS), 0, Input.GetAxisRaw(VERTICAL_INPUT_AXIS)).normalized;
        if (movement.magnitude >= 0.1f)
        {
            if (_camera.transform != null)
            {
                float targetAngle = Mathf.Atan2(movement.x, movement.z) * Mathf.Rad2Deg + _camera.transform.eulerAngles.y;
                _currentAngle = Mathf.SmoothDampAngle(_currentAngle, targetAngle, ref _currentAngleVelocity, _smoothRotationTime);
                transform.rotation = Quaternion.Euler(0, _currentAngleVelocity, 0);
                Vector3 rotatedMovement = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
                _characterController.Move(rotatedMovement * _speed * Time.deltaTime);
            }
        }
    }
    void HandleGravityAndJump()
    {
        if (_characterController.isGrounded && _velocityY < 0f)
        {
            _velocityY = _groundedGravity;
        }
        if (_characterController.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            _velocityY = Mathf.Sqrt(_jumpHeight * 2f * _gravity);
        }
        _velocityY -= _gravity * _gravityMultiplier * Time.deltaTime;
        _characterController.Move(Vector3.up * _velocityY * Time.deltaTime);
    }
}
