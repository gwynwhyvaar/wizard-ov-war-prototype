using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameObjectHealth : MonoBehaviour
{
    [SerializeField, Range(1, 200000f)] float _healthPoints = 100f;
    [SerializeField] GameObject _destroyEffect;
    [SerializeField] bool _isMainHero;

    public bool IsDestroyed { get; private set; }
    public void Damage(float damage) => TakeDamage(damage);
    private void TakeDamage(float damage)
    {
        _healthPoints -= damage;
        if (_healthPoints <= 0)
        {
            if (_isMainHero)
            {
                // go to death scene ...
                SceneManager.LoadScene("GameOverScene");
            }
            else
            {
                StartCoroutine(DestroyVFX());
                IsDestroyed = true;
                Destroy(gameObject, 5f);
            }
        }
    }
    IEnumerator DestroyVFX()
    {
        yield return new WaitForSeconds(3.94f);
        Instantiate(_destroyEffect, transform.position, Quaternion.identity);
    }
}
