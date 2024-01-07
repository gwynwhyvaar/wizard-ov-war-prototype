using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform[] _spawnPoints;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            foreach (var spawnPoint in _spawnPoints)
            {
                Instantiate(_projectilePrefab, spawnPoint.position, transform.rotation);
            }
        }
    }
}
