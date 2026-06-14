using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class EnemyNavMeshAI : MonoBehaviour
{
    private enum EnemyStates
    {
        Idle,
        Patrol,
        Chase,
        Attack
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
    [SerializeField] float chaseStoppingDistance = 2.0f;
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
            ChangeState(EnemyStates.Patrol);
        }
        else
        {
            ChangeState(EnemyStates.Idle);
        }
    }

    private void Update()
    {
        Debug.Log(currentState);

        CheckForPlayer();
        UpdateAnimation();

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
            case EnemyStates.Attack:
                UpdateAttack();
                break;
        }
    }

    private void CheckForPlayer()
    {
        if(player == null) { return; }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if(currentState != EnemyStates.Chase && distanceToPlayer <= chaseRange && distanceToPlayer > chaseStoppingDistance)
        {
            ChangeState(EnemyStates.Chase);
        }
        else if(currentState == EnemyStates.Chase && distanceToPlayer >= loseRange)
        {
            ChangeState(EnemyStates.Patrol);
        }
    }

    private void ChangeState (EnemyStates newState)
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
                EnterIdle();
                break;
            case EnemyStates.Patrol:
                EnterPatrol();
                break;
            case EnemyStates.Chase:
                EnterChase();
                break;
            case EnemyStates.Attack:
                EnterAttack();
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
        if (!HasPatrolPoints) { return; }

        if(randomPatrol && patrolPoints.Length > 1)
        {
            int nextIndex = patrolIndex;
            while(nextIndex == patrolIndex)
            {
                nextIndex = Random.Range(0, patrolPoints.Length);
            }

            patrolIndex = nextIndex;
        }
        else
        {
            patrolIndex++;

            if(patrolIndex >= patrolPoints.Length)
            {
                patrolIndex = 0;
            }
        }
    }

    //All Enemy States (Idle, Patrol, Chase)

    private void EnterIdle()
    {
        //Debug.Log("Entered Idle");

        _agent.isStopped = true;
        _agent.ResetPath();
        waitTimer = 0;
    }
    private void UpdateIdle()
    {
        // blehhh
    }

    private void EnterPatrol()
    {
        //Debug.Log("Entered Patrol");

        _agent.isStopped = false;
        _agent.speed = walkSpeed;
        _agent.stoppingDistance = patrolStoppingDistance;
        waitTimer = 0;

        SetCurrentPatrolDestination();
    }
    private void UpdatePatrol()
    {
        if (!HasPatrolPoints)
        {
            ChangeState(EnemyStates.Idle);
            return; // :)
        }
        if (!ReachedDestination())
        {
            return; 
        }

        _agent.isStopped = true;
        waitTimer += Time.deltaTime;
        if(waitTimer >= waypointBreakTime)
        {
            waitTimer = 0;
            ChooseNextPatrolPoint();
            _agent.isStopped = false;
            SetCurrentPatrolDestination();
        }
    }

    private void EnterChase()
    {
        //Debug.Log("Entered Chase");

        _agent.isStopped = false;
        _agent.speed = runSpeed;
        _agent.stoppingDistance = chaseStoppingDistance;
        waitTimer = 0;
    }
    private void UpdateChase()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if(player == null)
        {
            if (HasPatrolPoints)
            {
                ChangeState(EnemyStates.Patrol);
            }
            else
            {
                ChangeState(EnemyStates.Idle);
            }
        }

        //attack this man
        if(distanceToPlayer <= chaseStoppingDistance && currentState != EnemyStates.Attack)
        {
            ChangeState(EnemyStates.Attack);
        }
        else
        {
            _agent.isStopped = false;
            _agent.SetDestination(player.position);
        }
    }

    private void EnterAttack()
    {
        //Debug.Log("Entered Attack");

        _agent.isStopped = true;
        _agent.ResetPath();
        waitTimer = 0;
    }
    private void UpdateAttack()
    {
        Debug.Log("I AM KILLING THIS MAN!!!! ONE MILLION DAMAGE");
    }

    //Animation
    private void UpdateAnimation()
    {
        float animationSpeed = 0;

        bool isMoving = _agent.velocity.magnitude > 0.05f && !_agent.isStopped;

        if(currentState == EnemyStates.Patrol && isMoving)
        {
            animationSpeed = 0.11f;
        }
        else if(currentState == EnemyStates.Chase && isMoving)
        {
            animationSpeed = 0.76f;
        }
        
        if(currentState == EnemyStates.Attack)
        {
            _animator.SetBool("Attack", true);
        }
        else
        {
            _animator.SetBool("Attack", false);
        }
        
        _animator.SetFloat("Speed", animationSpeed, animationDampTimer, Time.deltaTime);
    }

    //Gizmos
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}
