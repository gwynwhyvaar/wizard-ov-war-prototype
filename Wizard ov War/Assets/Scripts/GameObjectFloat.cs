using UnityEngine;

public class GameObjectFloat : MonoBehaviour
{
    // User Inputs
    [SerializeField] float _degreesPerSecond = 15.0f;
    [SerializeField] float _amplitude = 0.5f;
    [SerializeField] float _frequency = 1f;
    [SerializeField] bool _shouldSpinAroundYAxis;

    // Position Storage Variables
    Vector3 _posOffset = new Vector3();
    Vector3 _tempPos = new Vector3();
    // Start is called before the first frame update
    void Start()
    {
        // Store the starting position & rotation of the object
        _posOffset = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (_shouldSpinAroundYAxis)
        {
            // Spin object around Y-Axis
            transform.Rotate(new Vector3(0f, Time.deltaTime * _degreesPerSecond, 0f), Space.World);
        }
        // Float up/down with a Sin()
        _tempPos = _posOffset;
        _tempPos.y += Mathf.Sin(Time.fixedTime * Mathf.PI * _frequency) * _amplitude;

        transform.position = _tempPos;
    }
}