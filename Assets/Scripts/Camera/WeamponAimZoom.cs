using UnityEngine;

public class WeamponAimZoom : MonoBehaviour
{
    [SerializeField] Transform _cameraZoomPosition;
    [SerializeField] Transform _oldCameraZoomRotation;

    // Update is called once per frame
    void Update() => AimCamera();
    void AimCamera()
    {
        if (Input.GetMouseButton(1))
        {
            transform.position = _cameraZoomPosition.position;
            transform.rotation = _cameraZoomPosition.rotation;
        }
        else
        {
            transform.position = _oldCameraZoomRotation.position;
            transform.rotation = _oldCameraZoomRotation.rotation;
            // how tDebug.Log($"Position: {_oldCameraZoomRotation.position.ToShortString()}, Rotation: {_oldCameraZoomRotation.rotation.ToShortString()}");
            //transform.LookAt(_oldCameraZoomRotation.position);
        }
    }
}
