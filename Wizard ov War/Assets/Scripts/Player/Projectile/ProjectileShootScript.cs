using UnityEngine;

public class ProjectileShootScript : MonoBehaviour
{
    [SerializeField] Rigidbody _projectileRigidBody;
    [SerializeField] float _projectileLaunchForce = 50f;
    [SerializeField] float _destroyAfterSeconds = 5f;
    // Start is called before the first frame update
    void Start()
    {
        _projectileRigidBody.velocity = transform.forward * _projectileLaunchForce;
    }

    // Update is called once per frame
    void Update()
    {
        Destroy(gameObject, _destroyAfterSeconds);
    }
}
