using UnityEngine;

public class ProjectileShootScript : MonoBehaviour
{
    [SerializeField] private Rigidbody _projectileRigidBody;
    [SerializeField] private float _projectileLaunchForce = 50f;
    [SerializeField] private float _destroyAfterSeconds = 5f;
    [SerializeField] [Range(10, 1000)] private float _damagePoint = 10.0f;
    [SerializeField] private bool _isPlayerTarget, _isHarmless;
    [SerializeField] private GameObject _collisionEffect;

    private const string ENEMY_TAG_NAME = "Enemy";
    private const string PLAYER_TAG_NAME = "Player";

    public float DamagePoint
    {
        get => _damagePoint;
        set => _damagePoint = value;
    }

    private void Start()
    {
        SetLaunchForce();
    }

    private void SetLaunchForce()
    {
        _projectileRigidBody.linearVelocity = transform.forward * _projectileLaunchForce;
    }

    private void Update()
    {
        Destroy(gameObject, _destroyAfterSeconds);
    }

    private void OnCollisionEnter(Collision collision)
    {
        var tag = _isPlayerTarget ? PLAYER_TAG_NAME : ENEMY_TAG_NAME;
        if (collision != null && collision.gameObject != null && collision.gameObject.tag.Equals(tag) && !_isHarmless)
        {
            var gameObjectHealth = collision.transform.GetComponent<GameObjectHealth>();
            if (gameObjectHealth != null)
            {
                Debug.Log(
                    $"sending same {DamagePoint} to {collision.gameObject.name} with health point {gameObjectHealth.GetHealth()}");
                gameObjectHealth.Damage(_damagePoint);
                // destroy the projectile prefab ..
                Destroy(gameObject);
            }
            else
            {
                Debug.Log($"Enemy Health Script is missing from the enemy with tag {collision.gameObject.tag}");
            }
        }

        if (_collisionEffect != null) Instantiate(_collisionEffect, transform.position, Quaternion.identity);
    }
}