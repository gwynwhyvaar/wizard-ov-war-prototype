using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform[] _spawnPoints;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            foreach (var spawnPoint in _spawnPoints)
            {
                Instantiate(_projectilePrefab, spawnPoint.position, transform.rotation);
            }
        }
    }
}
