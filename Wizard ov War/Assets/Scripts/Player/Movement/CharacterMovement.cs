using System.Collections;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    private CharacterController _characyerController;
    [Range(10, 100)] [SerializeField] private float _movementSpeed = 10.0f;
    [Range(10, 100)] [SerializeField] private float _dashSpeed = 10.0f;

    [Range(10, 100)] [SerializeField] private float _dashTime = 1.0f;

    // todo: add a gameobject for the dash particle here ...
    [SerializeField] private ParticleSystem _dustParticle;

    private const string HORIZONTAL_AXIS_BUTTON_NAME = "Horizontal";

    private const string VERTICAL_AXIS_BUTTON_NAME = "Vertical";

    // Start is called before the first frame update
    private void Start()
    {
        _characyerController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    private void Update()
    {
        HandlePlayerMovements();
    }

    private void HandlePlayerMovements()
    {
        var move = new Vector3(Input.GetAxis(HORIZONTAL_AXIS_BUTTON_NAME), 0, Input.GetAxis(VERTICAL_AXIS_BUTTON_NAME));
        _characyerController.Move(move * Time.deltaTime * _movementSpeed);
        Dash();
    }

    private void Dash()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && !PauseControl.IsGamePaused)
        {
            CreateDust();
            StartCoroutine(DashCoroutine());
        }
    }

    private IEnumerator DashCoroutine()
    {
        var startTime = Time.time;
        while (Time.time < startTime + _dashTime)
        {
            transform.Translate(transform.forward * _dashSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private void CreateDust()
    {
        _dustParticle.Play();
    }
}