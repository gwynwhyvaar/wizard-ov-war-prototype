using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenarioManager : MonoBehaviour
{
    [SerializeField] List<GameObject> _enemies;

    [SerializeField] GameObject _mustWinLevelGameObject;

    [SerializeField] string _levelName;
    [SerializeField] string _nextLevelName;
    [SerializeField] string _levelDescription;
    [SerializeField] string _levelObjectDescription;

    [SerializeField] bool _mustWinByCollectGameObject;
    [SerializeField] bool _mustWinByEnemyCount;

    [SerializeField] int _winEnemyCount;

    private int _enemyKillCount = 0;
    private void Update()
    {
        const string methodName = "ScenarioManager.Update()";
        if (_enemies != null)
        {
            Debug.Log($"{methodName}:: Win Enemy Count:{_winEnemyCount}, Total Enemies:{_enemies.Count}");
            /*
             * Scenarios to move to next level
             * 1. Must Win Level By Enemy count. 
             * 2. Must win level by Collecting Game object.
             */
            if (_winEnemyCount == _enemyKillCount && _mustWinByEnemyCount && !_mustWinByCollectGameObject)
            {
                Debug.Log($"{methodName}:: Going to the Next Scene/ Level {_nextLevelName}");
                // go to the next scene ..
                SceneManager.LoadScene(_nextLevelName);
            }
            if (_mustWinByCollectGameObject && !_mustWinByEnemyCount)
            {
                if (_mustWinLevelGameObject == null)
                {
                    Debug.Log($"{methodName}:: Going to the Next Scene/ Level {_nextLevelName}");
                    // go to the next scene ..
                    SceneManager.LoadScene(_nextLevelName);
                }
            }
        }
    }
    public void RemoveEnemy(string enemyName)
    {
        const string methodName = "RemoveEnemy()";
        Debug.Log($"{methodName}:: Attempting to remove: {enemyName}");
        if (_enemies != null)
        {
            var enemy = _enemies.FirstOrDefault(x => x.name.Equals(enemyName));
            if (enemy != null)
            {
                Debug.Log($"{methodName}:: removing enemy: {enemyName}");
                _enemies.Remove(enemy);
                _enemyKillCount++;
            }
        }
    }
    public void DeleteGameObject(string name)
    {
        const string methodName = "DeleteGameObject()";
        Debug.Log($"{methodName}:: removing game object {name}");
        if (_mustWinLevelGameObject != null && _mustWinLevelGameObject.name.Equals(name))
        {
            // set it to null
            _mustWinLevelGameObject = null;
        }
    }
    public string GetLevelName() => _levelDescription;
    public string GetLevelObjective() => _levelObjectDescription;
}
