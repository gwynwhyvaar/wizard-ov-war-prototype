using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    const string HORIZONTAL_INPUT_AXIS = "Horizontal";
    const string VERTICAL_INPUT_AXIS = "Vertical";
    const string JUMP_BUTTON_NAME = "Jump";

    [SerializeField] float _movementSpeed = 6f;
    [SerializeField] float _jumpForce = 5f;

    [SerializeField] Transform _groundCheckTransform;
    [SerializeField] LayerMask _groundLayerMask;

    private Rigidbody _rigidBody;
    // Start is called before the first frame update
    void Start()
    {
        _rigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis(HORIZONTAL_INPUT_AXIS);
        float verticalInput = Input.GetAxis(VERTICAL_INPUT_AXIS);

        _rigidBody.velocity = new Vector3(horizontalInput * _movementSpeed, _rigidBody.velocity.y, verticalInput * _movementSpeed);

        if (Input.GetButtonDown(JUMP_BUTTON_NAME) && IsPlayerOnGround())
        {
            _rigidBody.velocity = new Vector3(_rigidBody.velocity.x, _jumpForce, _rigidBody.velocity.z);
        }
    }

    bool IsPlayerOnGround() => Physics.CheckSphere(_groundCheckTransform.position, 0.1f, _groundLayerMask);
}
