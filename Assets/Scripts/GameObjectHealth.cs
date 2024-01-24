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
    public void AddLifePoint(float lifePoint) => GiveLife(lifePoint);
    public float GetHealth() => _health;
    private void TakeDamage(float damage)
    {
        _healthPoints -= damage;
        if (_hpTextMesh != null)
        {
            // update the HP text display on the game object
            _hpTextMesh.text = _healthtextFormat.Replace("%_healthPoints%", _health.ToString()).Replace("%_newHealthPoints%", _healthPoints.ToString());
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
                IsDestroyed = true;
                StartCoroutine(DestroyVFX());
                Destroy(gameObject, 1f);
            }
        }
    }
    private void GiveLife(float life)
    {
        _healthPoints += life;
        if (_hpTextMesh != null)
        {
            // update the HP text display on the game object
            _hpTextMesh.text = _healthtextFormat.Replace("%_healthPoints%", _health.ToString()).Replace("%_newHealthPoints%", _healthPoints.ToString());
        }
        else
        {
            Debug.Log(">>>> NO Textmesh assigned to this Game object! <<<<");
        }
    }
    IEnumerator DestroyVFX()
    {
        const string methodName = "DestroyVFX()";
        yield return new WaitForSeconds(0.94f);
        Instantiate(_destroyEffect, transform.position, Quaternion.identity);
        // get the scene object
        GameObject levelGameObject = GameObject.FindGameObjectWithTag("Level");
        if (levelGameObject != null)
        {
            ScenarioManager scenarioManager = levelGameObject.transform.GetComponent<ScenarioManager>();
            if (scenarioManager != null)
            {
                Debug.Log($"{methodName}:: calling to Remove {gameObject.name} using RemoveEnemy() method of Scenario Manager");
                // remove element ..
                scenarioManager.RemoveEnemy(gameObject.name);
            }
        }
    }
}
