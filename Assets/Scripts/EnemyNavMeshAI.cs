using Unity.Hierarchy;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.AI;

public class EnemyNavMeshAI : MonoBehaviour
{
    private enum EnemyStates
    {
        Idle,
        Patrol,
        Chase
    }

    [Header("References")]
    [SerializeField] Transform player;
    [SerializeField] Transform[] patrolPoints;

    [Header("Detection")]
    [SerializeField] private float chaseRange = 10f;
    [SerializeField] private float loseRange = 16f;

    [Header("Movement")]
    [SerializeField] float walkSpeed = 2f;
    [SerializeField] float runSpeed = 4f;
    [SerializeField] float patrolStoppingDistance = 0.2f;
    [SerializeField] float chaseStoppingDistance = 1.0f;
    [SerializeField] float waypointReachDistance = .5f;

    [Header("Miscellaneous")]
    [SerializeField] float waypointBreakTime = 3f;
    [SerializeField] bool randomPatrol = false;

    [Header("Animation")]
    [SerializeField] string speedParameter = "Speed";
    [SerializeField] float animationDampTimer = .5f;

    private NavMeshAgent _agent;
    private Animator _animator;
    private EnemyStates currentState;
    private bool stateInitialized;
    private int patrolIndex;
    private float waitTimer;

    //SHUT THE FUCK UP! STOP TYPING SO LOUD ON YOUR FUCKING KEYBOARD YOU'RE TYPING WITH TWO FINGERS!!!!!!!!
    //YOU LOOK LIKE A TWELVE YEAR OLD MADE ITS WAY INTO COLLEGE OVERSIZED SHIRT ASS OUT FALLING OUT PANTS LOOKIN ASS RETARD SHAVE OR SOMETHING HOLY SHIT 
    //man im pissed ugh i hate loud typers

    private bool HasPatrolPoints
    {
        get
        {
            return patrolPoints != null && patrolPoints.Length > 0;
        }
    }

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Start()
    {
        if (HasPatrolPoints)
        {

        }
    }

    private void Update(EnemyStates newState)
    {
        if (stateInitialized && currentState == newState)
        {
            return;
        }
        stateInitialized = true;
        currentState = newState;

        switch (currentState)
        {
            case EnemyStates.Idle:
                UpdateIdle();
                break;
            case EnemyStates.Patrol:
                UpdatePatrol();
                break;
            case EnemyStates.Chase:
                UpdateChase();
                break;
        }
    }

    private void CheckForPlayer()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if(currentState != EnemyStates.Chase && distanceToPlayer <= chaseRange)
        {
            ChangeState(EnemyStates.Chase);
        }
        else if(currentState == EnemyStates.Chase && distanceToPlayer <= loseRange)
        {
            ChangeState(EnemyStates.Patrol);
        }
    }

    private void ChangeState (EnemyStates currentState)
    {
        switch(currentState)
        {
            case EnemyStates.Idle:
                EnterIdle();
                break;
            case EnemyStates.Patrol:
                EnterPatrol();
                break;
            case EnemyStates.Chase:
                EnterChase();
                break;
        }
    }

    private bool ReachedDestination()
    {
        if (_agent.pathPending)
        {
            return false;
        }
        if(_agent.remainingDistance == Mathf.Infinity)
        {
            return false;
        }

        float reachedDistance = Mathf.Max(_agent.stoppingDistance, waypointReachDistance);

        return _agent.remainingDistance <= reachedDistance;
    }

    private void SetCurrentPatrolDestination()
    {
        if (!HasPatrolPoints) return;

        Transform point = patrolPoints[patrolIndex];
        if(point == null)
        {
            ChooseNextPatrolPoint();
            point = patrolPoints[patrolIndex];
        }
        else
        {
            _agent.SetDestination(point.position);
        }
    }

    private void ChooseNextPatrolPoint()
    {
        patrolIndex++;
    }

    //All Enemy States (Idle, Patrol, Chase)

    private void EnterIdle()
    {
        _agent.isStopped = true;
        _agent.ResetPath();
        waitTimer = 0;
    }
    private void UpdateIdle()
    {

    }

    private void EnterPatrol()
    {
        _agent.isStopped = false;
        _agent.angularSpeed = walkSpeed;
        _agent.stoppingDistance = patrolStoppingDistance;
        waitTimer = waypointBreakTime;
    }
    private void UpdatePatrol()
    {

    }

    private void EnterChase()
    {
        _agent.isStopped = false;
        _agent.angularSpeed = runSpeed;
        _agent.stoppingDistance = chaseStoppingDistance;
        waitTimer = 0;
    }
    private void UpdateChase()
    {

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}
