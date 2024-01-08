using UnityEngine;

public class GameObjectHealth : MonoBehaviour
{
    [SerializeField, Range(1, 200000f)] float _healthPoints = 100f;
    public bool IsDestroyed { get; private set; }
    public void Damage(float damage) => TakeDamage(damage);
    private void TakeDamage(float damage)
    {
        _healthPoints -= damage;
        if (_healthPoints <= 0)
        {
            IsDestroyed = true;
            Destroy(gameObject);
        }
    }
}
