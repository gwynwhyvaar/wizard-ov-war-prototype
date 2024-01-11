using System.Collections;

using UnityEngine;

public class GameObjectHealth : MonoBehaviour
{
    [SerializeField, Range(1, 200000f)] float _healthPoints = 100f;
    [SerializeField] GameObject _destroyEffect, _hitParticleEffect;
    public bool IsDestroyed { get; private set; }
    public void Damage(float damage) => TakeDamage(damage);
    private void TakeDamage(float damage)
    {
        if (_hitParticleEffect != null)
        {
            Instantiate(_hitParticleEffect, transform.position, Quaternion.identity);
        }
        _healthPoints -= damage;
        if (_healthPoints <= 0)
        {
            IsDestroyed = true;
            Destroy(gameObject, 5f);
            StartCoroutine(DestroyVFX());
        }
    }
    IEnumerator DestroyVFX()
    {
        yield return new WaitForSeconds(4.94f);
        Instantiate(_destroyEffect, transform.position, Quaternion.identity);
    }
}
