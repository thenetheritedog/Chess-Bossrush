using System.Collections;
using Unity.VisualScripting;
using UnityEditor.SearchService;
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
        protected float biasToCurrentState;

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

    protected float health;
    public float poise;
    protected float speed;
    protected float ranAction = 0f;
    protected float distanceToPlayer;
    protected float biasToThisState;


    protected bool rootAnimPlaying;
    bool grounded;
    protected bool inRangeOfAttack;
    bool poiseRecover = true;
    protected bool willingToChange = true;
    

    protected Vector3 whatIsTheNextPoint;
    protected Vector3 lookAtTarget;

    RaycastHit groundHit;


    

    public EnemyBaseState currentState;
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
        lookAtTarget = transform.position - player.transform.position;

        distanceToPlayer = lookAtTarget.magnitude;

        if (currentState == EnemyBaseState.Dead)
            return;
        
        if ((transform.position - player.transform.position).magnitude >= distanceUntilHit *
            (currentState != EnemyBaseState.Run || currentState != EnemyBaseState.DashAttacking ? 1f : 2f))
            inRangeOfAttack = false;

        if (!agent.pathPending)
        {
            agent.SetDestination(whatIsTheNextPoint);
        }
        if (!grounded)
        {
            rb.linearVelocity += Physics.gravity * Time.deltaTime;
        }
        else if (distanceToPlayer < distanceUntilHit *
            (currentState != EnemyBaseState.Run ? 1f : 2f) && !inRangeOfAttack && !rootAnimPlaying)
        {
            inRangeOfAttack = true;
            if (currentState == EnemyBaseState.Run && 0.5f < Random.Range(0f, 1f))
                currentState = EnemyBaseState.DashAttacking;
        }
        else
        {
            SwitchStates();
            if (currentState != EnemyBaseState.Block)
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
        if (currentState == EnemyBaseState.Dead)
            poise = poiseMax;
        if (poise > poiseMax)
        {
            AnimationPlay("stagger",true);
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
            if (rb.linearVelocity.magnitude < 0.5f && currentState == EnemyBaseState.Idle)
                rb.linearVelocity = Vector3.zero;
            transform.forward = Vector3.RotateTowards(transform.forward, lookAtTarget.normalized, 5f * Time.deltaTime, 1);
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

        EnemyBaseState state = OverrideStateSwitch();
        bool mayChange = false;
        biasToThisState = 0f;
        if (state == EnemyBaseState.MatchTheAura || rootAnimPlaying)
            biasToThisState = 1f;
        if (state != EnemyBaseState.Overidden)
        {
            switch (player.state)
            {
                case PlayerState.Idle:
                case PlayerState.SlowWalkUp:
                    if (state != EnemyBaseState.Run && !inRangeOfAttack)
                        state = ranAction < .2f ? EnemyBaseState.Idle : EnemyBaseState.SlowlyWalkingUp;
                    else if (!inRangeOfAttack)
                        state = EnemyBaseState.Idle;
                    mayChange = true;
                    break;
                case PlayerState.AuraFarmWalkHorizontal:
                    if (state != EnemyBaseState.Run && !inRangeOfAttack)
                        state = EnemyBaseState.MatchTheAura;
                    biasToThisState = 0.5f;
                    mayChange = true;
                    break;
                case PlayerState.Attack:
                    if ((player.transform.position - transform.position).magnitude < 1)
                        state = EnemyBaseState.Block;
                    else if (!inRangeOfAttack || state == EnemyBaseState.Run)
                    {
                        state = EnemyBaseState.Run;
                        if (inRangeOfAttack)
                            currentState = EnemyBaseState.DashAttacking;
                    }
                    break;
                case PlayerState.Dead:
                    state = EnemyBaseState.DisrespectTheDead;
                    currentState = state;
                    break;
                case PlayerState.PoiseBroken:
                case PlayerState.Hurt:
                    if (inRangeOfAttack)
                        state = EnemyBaseState.Attacking;
                    else
                        state = EnemyBaseState.Run;
                    biasToThisState = 1f;
                    break;
                default:
                    state = EnemyBaseState.Run;
                    if (inRangeOfAttack && state == EnemyBaseState.Run)
                        currentState = EnemyBaseState.DashAttacking;
                    break;
            }
        }
        if (mayChange && inRangeOfAttack)
        {
            state = EnemyBaseState.Attacking;
            biasToThisState = -0.1f;
        }
        if (rootAnimPlaying)
            currentState = state;
        if (willingToChange)
        {
            float willChange = Random.Range(biasToThisState, 1f);
            if (willChange > biasToCurrentState)
                currentState = state;
            animator.SetBool("attacks", currentState == EnemyBaseState.Attacking);
            StartCoroutine(RandomizeAction());
        }
    }

    protected virtual EnemyBaseState OverrideStateSwitch()
    {
        return currentState;
    }
    protected virtual void UsingStates()
    {
        lookAtTarget = player.transform.position - transform.position;
        switch (currentState)
        {
            case EnemyBaseState.Idle:
                whatIsTheNextPoint = transform.position;
                MoveToPoint();
                break;
            case EnemyBaseState.MatchTheAura:
                whatIsTheNextPoint = transform.position;
                whatIsTheNextPoint -= player.GetComponent<Rigidbody>().linearVelocity;
                speed = speedWalk;
                MoveToPoint();
                break;
            case EnemyBaseState.SlowlyWalkingUp:
                whatIsTheNextPoint = player.transform.position;
                if (Vector3.Angle(lookAtTarget, transform.forward) > 90)
                    whatIsTheNextPoint = transform.position + transform.forward;
                MoveToPoint();
                break;
            case EnemyBaseState.Run:
                whatIsTheNextPoint = player.transform.position;
                if (Vector3.Angle(lookAtTarget, transform.forward) > 90)
                    whatIsTheNextPoint = transform.position + transform.forward;
                speed = speedRun;
                MoveToPoint();
                break;
            case EnemyBaseState.Block:
                animator.SetBool("blocking", true);
                if (!rootAnimPlaying)
                    AnimationPlay("block");
                whatIsTheNextPoint = transform.position;
                MoveToPoint();
                break;
            case EnemyBaseState.DisrespectTheDead:
                speed = speedWalk/2;
                whatIsTheNextPoint = transform.position - player.transform.position;
                lookAtTarget *= -2;
                MoveToPoint();
                break;
            default:
                DoingOverrideStates();
                break;
        }
    }

    protected virtual void DoingOverrideStates()
    {
        switch (currentState)
        {
            case EnemyBaseState.Attacking:
                AttackPlayer("attack1");
                break;
            case EnemyBaseState.DashAttacking:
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
        if (currentState == EnemyBaseState.Dead)
            return;
        if (other.GetComponent<Weapon>() != null)
        {
            Weapon weapon = other.GetComponent<Weapon>();
            health -= currentState != EnemyBaseState.Block ? weapon.damageDealt : weapon.damageDealt / 4;
            poise += currentState != EnemyBaseState.Block ? weapon.poiseDealt : weapon.poiseDealt / 2;
            if (currentState == EnemyBaseState.Block)
                AudioClipTemp.PlayAudio(block,transform.position);
            player.gameUI.SetEnemyHealth(health / healthMax);

            StartCoroutine(PoiseGoDown());
            rb.linearVelocity += Vector3.Project(player.transform.position - transform.position, Vector3.up).normalized * 5;
            if (health < 0)
            {
                currentState = EnemyBaseState.Dead;
                AnimationPlay("death",true);
                StartCoroutine(GoToNextScene());
            }
        }
    }


    protected IEnumerator RandomizeAction()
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

    protected IEnumerator GoToNextScene()
    {
        yield return new WaitForSeconds(13f);
        int sceneLoading = SceneManager.GetActiveScene().buildIndex + 1;
        if (sceneLoading < SceneManager.sceneCount)
            SceneManager.LoadScene(sceneLoading);
        else
            SceneManager.LoadScene(0);
    }

}
public enum EnemyBaseState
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
    DisrespectTheDead,
    Overidden
}