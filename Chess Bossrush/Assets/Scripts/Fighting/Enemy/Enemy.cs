using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.Android;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    [Header("BossCombatProperties")]

    [SerializeField] float healthMax;
    [SerializeField] float poiseMax;
    [SerializeField] float poiseRecoverRate;
    [SerializeField] float poiseRecoverSpeed;
    public float damageDealt;
    public float poiseDealt;
    [SerializeField]
    [Range(0f,1f)]
        float biasToCurrentState;

    [Header("BossMovement")]

    
    [SerializeField] float speedWalk;
    [SerializeField] float speedRun;
    [SerializeField] float friction;
    [SerializeField] float distanceUntilHit;

    [Header("NessesaryComponents")]

    [SerializeField] Collider hitBox;
    [SerializeField] LayerMask defaultMask;

    [Header("Audio")]

    [SerializeField] AudioClip block;
    [SerializeField] AudioClip hit;

    protected FighterPlayerManager player;
    protected Animator animator;
    protected NavMeshAgent agent;
    protected Rigidbody rb;

    float health;
    public float poise;
    float speed;
    [SerializeField] float ranAction = 0f;


    bool rootAnimPlaying;
    bool grounded;
    bool inRangeOfAttack;
    bool poiseRecover = true;
    [SerializeField] bool willingToChange = true;
    

    Vector3 whatIsTheNextPoint;
    Vector3 lookAtTarget;

    RaycastHit groundHit;


    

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
        agent.autoBraking = true;
        agent.stoppingDistance = distanceUntilHit;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        grounded = GroundCheck();

        agent.nextPosition = transform.position;
        lookAtTarget = transform.position- player.transform.position;
        if (currentState == State.Dead)
            return;
        
        if ((transform.position - player.transform.position).magnitude >= distanceUntilHit *
            (currentState != State.Run || currentState != State.DashAttacking ? 1f : 2f))
            inRangeOfAttack = false;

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
        else
        {
            SwitchStates();
            if (currentState != State.Block)
                animator.SetBool("blocking", false);
        }
            
        if (!rootAnimPlaying)
            UsingStates();

    }

    private void Update()
    {

        if (poiseRecover)
            poise -= poiseRecoverRate * Time.deltaTime * health/healthMax;
        poise = Mathf.Max(0, poise);
        if (currentState == State.Dead)
            poise = poiseMax;
        if (poise > poiseMax)
        {
            AnimationPlay("stagger",true);
            StartCoroutine(FighterPlayerManager.OverTheTopEffects());
            poise = 0f;
        }
        player.gameUI.SetEnemyPoise(poise / poiseMax);
    }
    void AttackPlayer(string attackUsing)
    {
        if (!rootAnimPlaying)
        {
            AnimationPlay(attackUsing, true);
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
            transform.forward = Vector3.MoveTowards(transform.forward, lookAtTarget.normalized, 5f * Time.deltaTime);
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


    protected virtual void SwitchStates()
    {

        State state = currentState;
        bool mayChange = false;
        float biasToThisState = 0f;
        if (state == State.MatchTheAura || rootAnimPlaying)
            biasToThisState = 1f;
        switch (player.state)
        {
            case PlayerState.Idle:
            case PlayerState.SlowWalkUp:
                if (state != State.Run && !inRangeOfAttack)
                    state = ranAction < .2f ? State.Idle : State.SlowlyWalkingUp;
                else if (!inRangeOfAttack)
                    state = State.Idle;
                mayChange = true;
                break;
            case PlayerState.AuraFarmWalkHorizontal:
                if (state != State.Run && !inRangeOfAttack)
                    state = State.MatchTheAura;
                biasToThisState = 0.5f;
                mayChange = true;
                break;
            case PlayerState.Attack:
                if ((player.transform.position - transform.position).magnitude < 1)
                    state = State.Block;
                else if (!inRangeOfAttack || state == State.Run)
                {
                    state = State.Run;
                    if (inRangeOfAttack)
                        currentState = State.DashAttacking;
                }
                break;
            case PlayerState.Dead:
                state = State.DisrespectTheDead;
                currentState = state;
                break;
            case PlayerState.PoiseBroken:
            case PlayerState.Hurt:
                if (inRangeOfAttack)
                    state = State.Attacking;
                else
                    state = State.Run;
                biasToThisState = 1f;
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
            animator.SetBool("attacks", currentState == State.Attacking);
            StartCoroutine(RandomizeAction());
        }
    }
    protected virtual void UsingStates()
    {
        lookAtTarget = player.transform.position - transform.position;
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
                    AnimationPlay("block");
                whatIsTheNextPoint = transform.position;
                MoveToPoint();
                break;
            case State.DisrespectTheDead:
                speed = speedWalk/2;
                whatIsTheNextPoint = transform.position - player.transform.position;
                lookAtTarget *= -2;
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

    protected void AnimationPlay(string playAnimation, bool rootMotion = false)
    {
        TurnOffCollider();
        animator.Play(playAnimation);
        rootAnimPlaying = rootMotion;
        animator.applyRootMotion = rootMotion;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (currentState == State.Dead)
            return;
        if (other.GetComponent<Weapon>() != null)
        {
            Weapon weapon = other.GetComponent<Weapon>();
            health -= currentState != State.Block ? weapon.damageDealt : weapon.damageDealt / 4;
            poise += currentState != State.Block ? weapon.poiseDealt : weapon.poiseDealt / 2;
            if (currentState == State.Block)
                AudioClipTemp.PlayAudio(block,transform.position);
            player.gameUI.SetEnemyHealth(health / healthMax);

            StartCoroutine(PoiseGoDown());
            rb.linearVelocity += Vector3.Project(player.transform.position - transform.position, Vector3.up).normalized * 5;
            if (health < 0)
            {
                currentState = State.Dead;
                AnimationPlay("death",true);
                StartCoroutine(player.GoBackToMenu());
            }
        }
    }


    IEnumerator RandomizeAction()
    {
        willingToChange = false;
        yield return new WaitForSeconds(0.1f);
        willingToChange = true;
        ranAction = Random.Range(0f,1f);
    }

    IEnumerator PoiseGoDown()
    {
        poiseRecover = false;
        yield return new WaitForSeconds(1f);
        poiseRecover = true;
    }

}
public enum State
{
    Idle,
    MatchTheAura,
    Attacking,
    DashAttacking,
    SlowlyWalkingUp,
    Run,
    Block,
    PoiseBroken,
    Dead,
    DisrespectTheDead
}