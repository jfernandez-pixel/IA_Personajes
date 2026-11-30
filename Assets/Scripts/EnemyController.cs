using UnityEngine;
using UnityEngine.AI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public enum States //Lista para identificar los estados de la state machine
    {
        Patrolling,
        Chasing,
        Attacking,
    }

    public States currentState;
    private UnityEngine.AI.NavMeshAgent _agent;
    [SerializeField]private Transform[] _patrolPoints;
    [SerializeField]private int _patrolIndex;

    void Awake()
    {
        _agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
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
                Patrolling();
                break;
            case States.Chasing:
                Chasing();
                break;
            case States.Attacking:
                Attacking();
                break;
        }
    }

    void Patrolling()
    {
        if(_agent.remainingDistance < 0.5f)
        {
            SetRandomPatrolPoint();
        }
    }

    void Chasing()
    {

    }

    void Attacking()
    {

    }

    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0, _patrolPoints.Length);
        _agent.SetDestination(_patrolPoints[_patrolIndex].position);
    }
}
