using UnityEngine;
using UnityEngine.AI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public enum States //Lista para identificar los estados de la state machine
    {
        Patrolling,
        Chasing,
        Searching,
        Attacking,
    }

    public States currentState;
    private UnityEngine.AI.NavMeshAgent _agent;
    [SerializeField]private float _detectionRange = 2;

    private float _searchTimer;
    [SerializeField]private float _searchWaitTime = 15f;
    [SerializeField]private float _searchRadius = 5f;

    [SerializeField]private Transform[] _patrolPoints;
    [SerializeField]private int _patrolIndex;
    private Vector3 _playerLastPositionKnown;
    
    [SerializeField]private Transform _patrolAreaCenter;
    [SerializeField]private Vector2 _patrolAreaSize;
    private Transform _playerTransform;


    void Awake()
    {
        _agent = GetComponent<UnityEngine.AI.NavMeshAgent>();

        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Start()
    {
        currentState = States.Patrolling;
    }

    void Update()
    {
        switch (currentState) 
        {
            case States.Patrolling:
                Patrol();
                break;
            case States.Chasing:
                Chase();
                break;
            case States.Searching:
                Search();
                break;
            case States.Attacking:
                Attack();
                break;
        }
    }

    void Patrol()
    {
        if(PlayerOnRange())
        {
            currentState = States.Chasing;
        }
        if(_agent.remainingDistance < 0.5f)
        {
            //SetRandomPatrolPoint();
            SetRandomAreaPoint();
        }
    }

    void Chase()
    {
        if(!PlayerOnRange())
        {
            currentState = States.Searching;
        }
        _agent.SetDestination(_playerTransform.position);
    }

    void Search()
    {
        _searchTimer += Time.deltaTime;

        if(_searchTimer < _searchWaitTime)
        {
            if(_agent.remainingDistance < 0.5f)
            {
                SetRandomSearchPoint(_playerLastPositionKnown, _searchRadius, out randomPoint);
            }
        }
        else
        {
            currentState = States.Patrolling;
        }
    }

    void Attack()
    {

    }

    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0, _patrolPoints.Length);
        _agent.SetDestination(_patrolPoints[_patrolIndex].position);
    }

    void SetRandomAreaPoint()
    {
        float RandomX = Random.Range(-_patrolAreaSize.x / 2, _patrolAreaSize.x / 2);
        float RandomY = Random.Range(_patrolAreaSize.y / 2, _patrolAreaSize.y / 2);

        Vector3 RandomPoint = new Vector3(_patrolAreaCenter.position.x + RandomX, _patrolAreaCenter.position.y, _patrolAreaCenter.position.z + RandomY);
        _agent.SetDestination(RandomPoint);
    }

    void SetRandomSearchPoint(Vector3 center, float radius)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * radius;

        NavMeshHit hit;
        if(NavMesh.SamplePosition(randomPoint, out hit, NavMesh.AllAreas))
        {
            _agent.SetDestination(hit.position);
        }
    }

    bool PlayerOnRange()
    {
        return Vector3.Distance(transform.position,_playerTransform.position) < _detectionRange;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(_patrolAreaCenter.position, new Vector3(_patrolAreaSize.x, 2, _patrolAreaSize.y));

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);
    }
}
