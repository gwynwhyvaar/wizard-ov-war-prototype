using UnityEngine;

public class BreathingScript : MonoBehaviour
{
    [SerializeField] GameObject _targetGameObject;
    [SerializeField] float _expandDuration = 1.0f;
    [SerializeField] Vector3 _breatheIn, _breathOut;
    [SerializeField] bool _isPulsing = false;

    private float _currentTime = 0f;
    private bool _isBreathingIn = true;
    // Start is called before the first frame update
    void Awake()
    {
        if (!_targetGameObject)
        {
            _targetGameObject = this.gameObject;
        }
    }

    // Update is called once per frame
    void Update() => BreathUpdate();
    void BreathUpdate()
    {
        if (_isPulsing)
        {
            Vector3 targetScale = _isBreathingIn ? _breatheIn : _breathOut;
            Vector3 startScale = _isBreathingIn ? _breathOut : _breatheIn;

            _currentTime += Time.deltaTime;

            float lerpFactor = _currentTime / _expandDuration;

            _targetGameObject.transform.localScale = Vector3.Lerp(startScale, targetScale, lerpFactor);
            if (lerpFactor >= 1.0f)
            {
                _isBreathingIn = !_isBreathingIn;
                _currentTime = 0f;
            }
        }
    }
}
