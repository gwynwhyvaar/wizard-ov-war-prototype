using UnityEngine;

public class CameraWizardFollow : MonoBehaviour
{
    [SerializeField] Transform _playerTransform;
    [SerializeField] Vector3 _offset;
    [SerializeField] float _smoothSpeed = 5f;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void LateUpdate() => CameraFollow();
    void CameraFollow()
    {
        Vector3 desiredPosition = _playerTransform.position + _offset;
        Vector3 smoothPosition = Vector3.Lerp(transform.position, desiredPosition, _smoothSpeed * Time.deltaTime);
        transform.position = smoothPosition;
        transform.LookAt(_playerTransform);
    }
}
