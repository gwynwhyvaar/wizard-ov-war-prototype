using UnityEngine;

public class SpinScript : MonoBehaviour
{
    [SerializeField] float _speed = 0.09f;
    [SerializeField] bool _shouldSpin = true;

    // Update is called once per frame
    void Update()
    {
        if (_shouldSpin)
        {
            // rotate along the y axis
            transform.Rotate(0, _speed, 0);
            // gameObject.transform.rotation = Quaternion.Euler(0, _speed, _speed);
            // Debug.Log("Spinning game object: " + gameObject.name);
        }
    }
}
