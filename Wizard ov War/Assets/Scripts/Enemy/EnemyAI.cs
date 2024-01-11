using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform _targetTransform;
    [SerializeField] GameObject _projectilePrefab;
    [SerializeField] float _fireRate = 2f, _enemyRange = 20f;
    [SerializeField] Transform[] _projectileSpawnPoint;
    [SerializeField] private AudioClip _shootAudioClip;
    private AudioSource _audioSource;

    private NavMeshAgent _navMeshAgent;
    private float _countDownBetweenFire = 0f, _distanceBetweenTarget;    // Start is called before the first frame update
    void Start()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _audioSource = GetComponent<AudioSource>();
    }
    // Update is called once per frame
    void Update() => HandleEnemyBehaviour();
    void ChasePlayer()
    {
        _distanceBetweenTarget = Vector3.Distance(_targetTransform.position, transform.position);
        Debug.Log($"Distance between Enemy: {gameObject.name} and {_targetTransform.name} is Enemy-distance:{transform.position} Player-distance:{_targetTransform.position} is: {_distanceBetweenTarget}");
        if (_distanceBetweenTarget <= _enemyRange)
        {
            _navMeshAgent.SetDestination(_targetTransform.position);
        }
    }
    void Attack()
    {
        if (_distanceBetweenTarget <= _navMeshAgent.stoppingDistance)
        {
            if (_countDownBetweenFire <= 0f)
            {
                foreach (var spawnPoint in _projectileSpawnPoint)
                {
                    Instantiate(_projectilePrefab, spawnPoint.position, transform.rotation);
                    _audioSource.PlayOneShot(_shootAudioClip, 0.5f);
                }
                _countDownBetweenFire = 1f / _fireRate;
            }
            _countDownBetweenFire -= Time.deltaTime;
        }
    }
    void HandleEnemyBehaviour()
    {
        ChasePlayer();
        Attack();
    }
}
