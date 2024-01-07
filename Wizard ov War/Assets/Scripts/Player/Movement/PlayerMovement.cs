using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody _rigidBody;

    [SerializeField] Transform _groundCheckTransform;
    [SerializeField] LayerMask _groundLayerMask;

    [Range(10, 100)][SerializeField] float _jumpSpeed = 10.0f;
    [Range(10, 100)][SerializeField] float _movementSpeed = 10.0f;
    [Range(0.1f, 20f)][SerializeField] float _groundCheckRadius = 0.1f;

    const string JUMP_BUTTON_NAME = "Jump";
    const string HORIZONTAL_AXIS_BUTTON_NAME = "Horizontal";
    const string VERTICAL_AXIS_BUTTON_NAME = "Vertical";

    [SerializeField] float _clockWise = 1000f;
    [SerializeField] float _counterClockWise = -5.0f;
    void Start()
    {
        _rigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update() => HandlePlayerMovement();
    void Jump()
    {
        if (Input.GetButtonDown(JUMP_BUTTON_NAME) && IsGrounded())
        {
            if (_rigidBody != null)
            {
                _rigidBody.velocity = new Vector3(_rigidBody.velocity.x, _jumpSpeed, _rigidBody.velocity.z);
            }
        }
    }
    void Move()
    {
        /*float horizontalInput = Input.GetAxis(HORIZONTAL_AXIS_BUTTON_NAME);
        float verticalInput = Input.GetAxis(VERTICAL_AXIS_BUTTON_NAME);

        _rigidBody.velocity = new Vector3(horizontalInput * _movementSpeed, _rigidBody.velocity.y, verticalInput * _movementSpeed);*/
        // transform.position += Vector3.forward * Time.deltaTime * _movementSpeed;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            transform.position += transform.forward * Time.deltaTime * _movementSpeed;
        }
        else
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            transform.position -= transform.forward * Time.deltaTime * _movementSpeed;
        }
        else if (Input.GetKey(KeyCode.L)) // strafe left
        {
            _rigidBody.position += Vector3.left * Time.deltaTime * _movementSpeed;
        }
        else if (Input.GetKey(KeyCode.R)) // strafe right
        {
            _rigidBody.position += Vector3.right * Time.deltaTime * _movementSpeed;
        }
    }
    private void Rotate()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(0f, Time.deltaTime * _counterClockWise, 0f);
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(0f, Time.deltaTime * _clockWise, 0f);
        }
    }
    void HandlePlayerMovement()
    {
        Rotate();
        Move();
        Jump();
    }
    bool IsGrounded() => Physics.CheckSphere(_groundCheckTransform.position, _groundCheckRadius, _groundLayerMask);
}
