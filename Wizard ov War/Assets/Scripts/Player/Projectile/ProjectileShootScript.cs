using UnityEngine;

public class ProjectileShootScript : MonoBehaviour
{
    [SerializeField] Rigidbody _projectileRigidBody;
    [SerializeField] float _projectileLaunchForce = 50f;
    [SerializeField] float _destroyAfterSeconds = 5f;
    [SerializeField, Range(10, 1000)] float _damagePoint = 10.0f;
    [SerializeField] bool _isPlayerTarget, _isHarmless;
    [SerializeField] GameObject _collisionEffect;

    const string ENEMY_TAG_NAME = "Enemy";
    const string PLAYER_TAG_NAME = "Player";
    public float DamagePoint
    {
        get
        {
            return _damagePoint;
        }
        set
        {
            _damagePoint = value;
        }
    }
    void Start() => SetLaunchForce();
    void SetLaunchForce()
    {
        _projectileRigidBody.velocity = transform.forward * _projectileLaunchForce;
    }
    void Update() => Destroy(gameObject, _destroyAfterSeconds);
    private void OnCollisionEnter(Collision collision)
    {
        var tag = (_isPlayerTarget) ? PLAYER_TAG_NAME : ENEMY_TAG_NAME;
        if (collision != null && collision.gameObject != null && collision.gameObject.tag.Equals(tag) && !_isHarmless)
        {
            GameObjectHealth gameObjectHealth = collision.transform.GetComponent<GameObjectHealth>();
            if (gameObjectHealth != null)
            {
                Debug.Log($"sending same {DamagePoint} to {collision.gameObject.name} with health point {gameObjectHealth.GetHealth()}");
                gameObjectHealth.Damage(_damagePoint);
                // destroy the projectile prefab ..
                Destroy(gameObject);
            }
            else
            {
                Debug.Log($"Enemy Health Script is missing from the enemy with tag {collision.gameObject.tag}");
            }
        }
        if (_collisionEffect != null)
        {
            Instantiate(_collisionEffect, transform.position, Quaternion.identity);
        }
    }
}
