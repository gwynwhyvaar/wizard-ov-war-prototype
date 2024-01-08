using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform _targetTransform;
    [SerializeField] GameObject _projectilePrefab;
    [SerializeField] float _fireRate = 2f;
    [SerializeField] Transform[] _projectileSpawnPoint;

    private NavMeshAgent _navMeshAgent;
    private float _countDownBetweenFire = 0f;    // Start is called before the first frame update
    void Start()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
    }
    // Update is called once per frame
    void Update() => HandleEnemyBehaviour();
    void ChasePlayer() => _navMeshAgent.SetDestination(_targetTransform.position);
    void Attack()
    {
        if (_countDownBetweenFire <= 0f)
        {
            foreach (var spawnPoint in _projectileSpawnPoint)
            {
                Instantiate(_projectilePrefab, spawnPoint.position, transform.rotation);
            }
            _countDownBetweenFire = 1f / _fireRate;
        }
        _countDownBetweenFire -= Time.deltaTime;
    }
    void HandleEnemyBehaviour()
    {
        ChasePlayer();
        Attack();
    }
}
