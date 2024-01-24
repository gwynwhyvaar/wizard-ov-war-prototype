using UnityEngine;

public class WeaponZoom : MonoBehaviour
{
    [SerializeField] GameObject _mainCamera;
    [SerializeField] GameObject _aimCamera;
    [SerializeField] Canvas _crossHairCanvas;
    // Update is called once per frame
    void Update() => Zoom();
    void Zoom()
    {
        if (Input.GetMouseButton(1))
        {
            // set the aim camera 
            _mainCamera.SetActive(false);
            _aimCamera.SetActive(true);

            _crossHairCanvas.enabled = true;
        }
        else
        {
            // set the main camera 
            _mainCamera.SetActive(true);
            _aimCamera.SetActive(false);
            _crossHairCanvas.enabled = false;
        }
    }
}
