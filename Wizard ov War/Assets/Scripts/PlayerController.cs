using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float _speed; // speed of the character'ss movement
    Vector2 _move; // to handle the movement position
    Vector2 _mouseLook;
    Vector2 _joyStickLook;
    Vector3 _rotationTarget;
    [SerializeField] bool _isPc = true;

    // callback to handle move events
    public void OnMove(InputAction.CallbackContext context)
    {
        _move = context.ReadValue<Vector2>();
    }
    public void OnMouseLook(InputAction.CallbackContext context)
    {
        _mouseLook = context.ReadValue<Vector2>();
    }
    public void OnJoyStickLook(InputAction.CallbackContext context)
    {
        _joyStickLook = context.ReadValue<Vector2>();
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update() => Move();
    public void MovePlayer()
    {
        Vector3 movement = new Vector3(_move.x, 0f, _move.y);
        if (movement != Vector3.zero) // this prevents snapping back to default postion.
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), 0.15f);
        }
        transform.Translate(movement * _speed * Time.deltaTime, Space.World);
    }
    public void Move()
    {
        if (_isPc)
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(_mouseLook);
            if (Physics.Raycast(ray, out hit))
            {
                _rotationTarget = hit.point;
            }
            MovePlayerWithAim();
        }
        else
        {
            if (_joyStickLook.x == 0 && _joyStickLook.y == 0)
            {
                MovePlayer();
            }
            else
            {
                MovePlayerWithAim();
            }
        }
    }
    public void MovePlayerWithAim()
    {
        if (_isPc)
        {
            var lookPostition = _rotationTarget - transform.position;
            lookPostition.y = 0;
            var rotation = Quaternion.LookRotation(lookPostition);
            Vector3 aimDirection = new Vector3(_rotationTarget.x, 0f, _rotationTarget.z);
            if (aimDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 0.15f);
            }
        }
        else
        {
            Vector3 aimDirection = new Vector3(_joyStickLook.x, 0f, _joyStickLook.y);
            if (aimDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(aimDirection), 0.15f);
            }
        }
        Vector3 movement = new Vector3(_move.x, 0f, _move.y);
        transform.Translate(movement * _speed * Time.deltaTime, Space.World);
    }
}
