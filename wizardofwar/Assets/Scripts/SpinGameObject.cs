using UnityEngine;

public class SpinGameObject : MonoBehaviour
{
    [SerializeField] float _yAxis = 0.09f;

    // Update is called once per frame
    void Update()
    {
        // rotate along the y axis
        transform.Rotate(0, _yAxis, 0);
    }
}
