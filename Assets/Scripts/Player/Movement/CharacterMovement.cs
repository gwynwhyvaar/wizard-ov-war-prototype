using System.Collections;

using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    private CharacterController _characyerController;
    [Range(10, 100)][SerializeField] float _movementSpeed = 10.0f;
    [Range(10, 100)][SerializeField] float _dashSpeed = 10.0f;
    [Range(10, 100)][SerializeField] float _dashTime = 1.0f;
    // todo: add a gameobject for the dash particle here ...
    [SerializeField] ParticleSystem _dustParticle;

    const string HORIZONTAL_AXIS_BUTTON_NAME = "Horizontal";
    const string VERTICAL_AXIS_BUTTON_NAME = "Vertical";
    // Start is called before the first frame update
    void Start()
    {
        _characyerController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update() => HandlePlayerMovements();

    void HandlePlayerMovements()
    {
        Vector3 move = new Vector3(Input.GetAxis(HORIZONTAL_AXIS_BUTTON_NAME), 0, Input.GetAxis(VERTICAL_AXIS_BUTTON_NAME));
        _characyerController.Move(move * Time.deltaTime * _movementSpeed);
        Dash();
    }
    void Dash()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && !PauseControl.IsGamePaused)
        {
            CreateDust();
            StartCoroutine(DashCoroutine());
        }
    }
    private IEnumerator DashCoroutine()
    {
        float startTime = Time.time;
        while (Time.time < startTime + _dashTime)
        {
            transform.Translate(transform.forward * _dashSpeed * Time.deltaTime);
            yield return null;
        }
    }
    void CreateDust()
    {
        _dustParticle.Play();
    }
}
