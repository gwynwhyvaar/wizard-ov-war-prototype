using System;
using System.Collections;

using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameObjectHealth : MonoBehaviour
{
    [SerializeField, Range(1, 200000f)] float _healthPoints = 100f;
    [SerializeField] GameObject _destroyEffect;
    [SerializeField] bool _isMainHero;
    [SerializeField] TextMeshPro _hpTextMesh;

    private float _health;
    private string _healthtextFormat;

    public void Start()
    {
        _health = _healthPoints;
        if (_hpTextMesh != null)
        {
            // %_newHealthPoints%/%_healthPoints%
            _healthtextFormat = _hpTextMesh.text;
            _hpTextMesh.text = _hpTextMesh.text.Replace("%_healthPoints%", _health.ToString()).Replace("%_newHealthPoints%", _health.ToString());
        }
        else
        {
            Debug.Log(">>>> NO Textmesh assigned to this Game object! <<<<");
        }
    }
    public bool IsDestroyed { get; private set; }
    public void Damage(float damage) => TakeDamage(damage);
    private void TakeDamage(float damage)
    {
        _healthPoints -= damage;
        if (_hpTextMesh != null)
        {
            /*Debug.Log($"Health text Format: {_healthtextFormat}");
            Debug.Log($"Player current health: {_healthPoints}");*/
            _hpTextMesh.text = _healthtextFormat.Replace("%_healthPoints%", _health.ToString()).Replace("%_newHealthPoints%", _healthPoints.ToString());
            // Debug.Log($"HP Text {_hpTextMesh.text}");
        }
        else
        {
            Debug.Log(">>>> NO Textmesh assigned to this Game object! <<<<");
        }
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
