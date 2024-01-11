using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private AudioClip _shootAudioClip;
    private AudioSource _audioSource;
    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            foreach (var spawnPoint in _spawnPoints)
            {
                Instantiate(_projectilePrefab, spawnPoint.position, transform.rotation);
                // toto: play sound fx
                _audioSource.PlayOneShot(_shootAudioClip, 0.5f);
            }
        }
    }
}
