using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    [Header("BossAttackProperties")]

    public float damageDealt;
    [SerializeField]
    [Range(0f,1f)]
        float biasToCurrentState;

    [Header("BossMovement")]

    [SerializeField] float healthMax;
    [SerializeField] float speedWalk;
    [SerializeField] float speedRun;
    [SerializeField] float friction;
    [SerializeField] float distanceUntilHit;

    [SerializeField] Collider hitBox;
    [SerializeField] LayerMask defaultMask;

    FighterPlayerManager player;
    Animator animator;
    NavMeshAgent agent;
    Rigidbody rb;

    float health;
    float speed;
    [SerializeField] float ranAction = 0f;


    bool rootAnimPlaying;
    bool grounded;
    bool inRangeOfAttack;
    [SerializeField] bool willingToChange = true;
    

    Vector3 whatIsTheNextPoint;

    RaycastHit groundHit;


    public enum State
    {
        Idle,
        MatchTheAura,
        Attacking,
        DashAttacking,
        SlowlyWalkingUp,
        Run,
        Block
    }

    public State currentState;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        player = FindAnyObjectByType<FighterPlayerManager>();
        health = healthMax;
        agent.updatePosition = true;
        agent.updateRotation = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        grounded = GroundCheck();

        agent.nextPosition = transform.position;

        if (!agent.pathPending)
        {
            agent.SetDestination(whatIsTheNextPoint);
        }
        if (!grounded)
        {
            rb.linearVelocity += Physics.gravity * Time.deltaTime;
        }
        else if ((transform.position - player.transform.position).magnitude < distanceUntilHit *
            (currentState != State.Run ? 1f : 2f) && !inRangeOfAttack && !rootAnimPlaying)
        {
            inRangeOfAttack = true;
            if (currentState == State.Run && 0.5f < Random.Range(0f, 1f))
                currentState = State.DashAttacking;
        }
        else if (!rootAnimPlaying)
        {
            SwitchStates();
            if (currentState != State.Block)
                animator.SetBool("blocking", false);
        }
        else
            inRangeOfAttack = false;

        UsingStates();

    }

    void AttackPlayer(string attackUsing)
    {
        if (!rootAnimPlaying)
        {
            animator.Play(attackUsing, 0);
            animator.applyRootMotion = true;
            rootAnimPlaying = true;
        }
        transform.forward = player.transform.position - transform.position;
        rb.linearVelocity = animator.deltaPosition / Time.deltaTime;
        rb.linearVelocity = rb.linearVelocity.magnitude * Vector3.ProjectOnPlane(rb.linearVelocity, groundHit.normal).normalized;
    }

    void MoveToPoint()
    {
        if (grounded)
        {
            rb.linearVelocity += agent.desiredVelocity.normalized * Time.deltaTime * speed;
            rb.linearVelocity -= rb.linearVelocity * Time.deltaTime * friction;
            if (rb.linearVelocity.magnitude < 0.5f && currentState == State.Idle)
                rb.linearVelocity = Vector3.zero;
            transform.forward = Vector3.MoveTowards(transform.forward, (player.transform.position - transform.position).normalized, 5f * Time.deltaTime);
            animator.SetFloat("speedZ", Vector3.Dot(rb.linearVelocity, transform.forward));
            animator.SetFloat("speedX", Vector3.Dot(rb.linearVelocity, transform.right));
        }
    }

    public void TurnOnCollider()
    {
        hitBox.enabled = true;
    }

    public void TurnOffCollider()
    {
        hitBox.enabled = false;
    }

    public void RemoveRootMotion()
    {
        rootAnimPlaying = false;
        animator.applyRootMotion = false;

    }
    bool GroundCheck()
    {

        if (Physics.Raycast(transform.position + Vector3.up / 2, -Vector3.up, out groundHit, grounded ? 0.65f : 0.55f, defaultMask))
        {
            Vector3 groundHitPoint = transform.position;
            groundHitPoint.y = groundHit.point.y;
            rb.MovePosition(groundHitPoint);
            return true;
        }
        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Weapon>() != null)
        {
            health -= currentState != State.Block ? other.GetComponent<Weapon>().damageDealt : other.GetComponent<Weapon>().damageDealt / 4;
            player.gameUI.SetEnemyHealth(health / healthMax);
            rb.linearVelocity += Vector3.Project(player.transform.position - transform.position, Vector3.up).normalized * 5;
            if (health < 0)
            {
                animator.Play("death");
                rootAnimPlaying = true;
                animator.applyRootMotion = true;
                StartCoroutine(player.GoBackToMenu());
            }
        }
    }


    protected virtual void SwitchStates()
    {

        State state = currentState;
        bool mayChange = false;
        float biasToThisState = 0f;
        if (state == State.MatchTheAura || rootAnimPlaying)
            biasToThisState = 1000f;
        switch (player.state)
        {
            case FighterPlayerManager.PlayerState.Idle:
            case FighterPlayerManager.PlayerState.SlowWalkUp:
                if (state != State.Run && !inRangeOfAttack)
                    state = ranAction < .2f ? State.Idle : State.SlowlyWalkingUp;
                else if (!inRangeOfAttack)
                    state = State.Idle;
                mayChange = true;
                break;
            case FighterPlayerManager.PlayerState.AuraFarmWalkHorizontal:
                if (state != State.Run && !inRangeOfAttack)
                    state = State.MatchTheAura;
                biasToThisState = 0.5f;
                mayChange = true;
                break;
            case FighterPlayerManager.PlayerState.Attack:
                if ((player.transform.position - transform.position).magnitude < 1)
                    state = State.Block;
                else
                {
                    state = State.Run;
                    if (inRangeOfAttack)
                        currentState = State.DashAttacking;
                }
                break;
            default:
                state = State.Run;
                if (inRangeOfAttack)
                    currentState = State.DashAttacking;
                break;
        }
        if (mayChange && inRangeOfAttack)
        {
            state = State.Attacking;
            biasToThisState = -0.1f;
        }
        if (rootAnimPlaying)
            currentState = state;
        if (willingToChange)
        {
            float willChange = Random.Range(biasToThisState, 1f);
            if (willChange > biasToCurrentState)
                currentState = state;

            StartCoroutine(RandomizeAction());
        }
    }
    protected virtual void UsingStates()
    {
        switch (currentState)
        {
            case State.Idle:
                whatIsTheNextPoint = transform.position;
                MoveToPoint();
                break;
            case State.MatchTheAura:
                whatIsTheNextPoint = transform.position;
                whatIsTheNextPoint -= player.GetComponent<Rigidbody>().linearVelocity;
                speed = speedWalk;
                MoveToPoint();
                break;
            case State.SlowlyWalkingUp:
                whatIsTheNextPoint = player.transform.position;
                speed = speedWalk;
                MoveToPoint();
                break;
            case State.Run:
                whatIsTheNextPoint = player.transform.position;
                speed = speedRun;
                MoveToPoint();
                break;
            case State.Block:
                animator.SetBool("blocking", true);
                if (!rootAnimPlaying)
                    animator.Play("block");
                whatIsTheNextPoint = transform.position;
                MoveToPoint();
                break;
            default:
                DoingAttackingStates();
                break;
        }
    }

    protected virtual void DoingAttackingStates()
    {
        switch (currentState)
        {
            case State.Attacking:
                AttackPlayer("attack1");
                break;
            case State.DashAttacking:
                AttackPlayer("dashAttack");
                break;
        }
            
    }
    
    IEnumerator RandomizeAction()
    {
        willingToChange = false;
        yield return new WaitForSeconds(0.1f);
        willingToChange = true;
        if (biasToCurrentState < Random.Range(0f, 1f))
            ranAction = Random.Range(0f,1f);
    }
}
