using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private AudioClip _shootAudioClip;
    [SerializeField] private float _fireRate;
    private float _lastTimeFired;
    // Update is called once per frame
    void FixedUpdate()
    {
        if (gameObject == null) return;
        if (Input.GetMouseButton(0) && Time.time >= _lastTimeFired + (1 / _fireRate))
        {
            foreach (var spawnPoint in _spawnPoints)
            {
                Instantiate(_projectilePrefab, spawnPoint.position, transform.rotation);
            }
            _lastTimeFired = Time.time;
        }
    }
}
