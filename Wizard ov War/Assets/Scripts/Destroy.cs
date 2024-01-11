using UnityEngine;

public class DestroyGameObject : MonoBehaviour
{
    [SerializeField] private float _destroyAfterSeconds;
    // Update is called once per frame
    void Update() => Destroy(gameObject, _destroyAfterSeconds);
}
