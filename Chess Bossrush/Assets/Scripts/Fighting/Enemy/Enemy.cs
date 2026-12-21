
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    [Header("BossCombatProperties")]

    [SerializeField] protected float healthMax;
    [SerializeField] protected float poiseMax;
    [SerializeField] float poiseRecoverRate;
    [SerializeField] protected float poiseRecoverSpeed;

    [SerializeField]
    [Range(0f, 1f)]
    protected float biasToCurrentState;



    [Header("BossMovement")]


    [SerializeField] float speedWalk;
    [SerializeField] float speedRun;
    [SerializeField] float friction;
    [SerializeField] float distanceUntilHit;

    [Header("NessesaryComponents")]

    [SerializeField] Collider hitBox;
    [SerializeField] LayerMask defaultMask;
    [SerializeField] public Weapon weapon;
    [SerializeField] ParticleSystem parryParticles;
    [SerializeField] ParticleSystem glareParticles;

    [Header("Audio")]

    [SerializeField] protected AudioClip block;
    [SerializeField] protected AudioClip parry;
    [SerializeField] AudioClip hit;

    [Header("BossStats")]

    protected float health;
    public float poise;
    protected float speed;
    protected float ranAction = 0f;
    protected float distanceToPlayer;
    protected float biasToThisState;
    public EnemyBaseState currentState;

    [Header("BossAttacks")]
    [SerializeField] protected Attacks attack1;
    [SerializeField] protected Attacks attack2;
    [SerializeField] protected Attacks dashAttack;
    [SerializeField] protected Attacks currentAttack;
    protected Combo[] combos;
    int currentCombo;

    protected FighterPlayerManager player;
    public AnimationManager anim;
    protected NavMeshAgent agent;
    protected Rigidbody rb;

    



    bool grounded;
    protected bool inRangeOfAttack;
    protected bool poiseRecover = true;
    protected bool willingToChange = true;
   
    protected int untilParry =0;

    protected Vector3 whatIsTheNextPoint;
    protected Vector3 lookAtTarget;

    RaycastHit groundHit;

    public Coroutine poiseCoroutine;
    protected Coroutine parryCoroutine;
    

    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<AnimationManager>();
        player = FindAnyObjectByType<FighterPlayerManager>();
        health = healthMax;
        agent.updatePosition = true;
        agent.updateRotation = true;
        agent.autoBraking = true;
        agent.stoppingDistance = distanceUntilHit;
        currentAttack = attack1;
        SetUpAllAttackFowarding();
    }
    
    protected virtual void SetUpAllAttackFowarding()
    {
        combos = new Combo[]
        {
            new Combo(new Attacks[] {attack1,attack2},4f),
        };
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
        // checks if the enemy is in range of target (adds more range if a dash attack could happen)
        if ((transform.position - player.transform.position).magnitude >= distanceUntilHit *
            (currentState != EnemyBaseState.Run || currentState != EnemyBaseState.Attacking ? 1f : 2f))
            inRangeOfAttack = false;

        if (!agent.pathPending)
            agent.SetDestination(whatIsTheNextPoint);

        if (!grounded)
            rb.linearVelocity += Physics.gravity * Time.deltaTime;
        else if (distanceToPlayer < distanceUntilHit *
            (currentState != EnemyBaseState.Run ? 1f : 2f) && !inRangeOfAttack && !anim.rootAnimPlaying)
        {
            inRangeOfAttack = true;
            if (currentState == EnemyBaseState.Run && 0.5f < Random.Range(0f, 1f))
                currentState = EnemyBaseState.Attacking;
        }
        else
        {
            SwitchStates();
            if (currentState != EnemyBaseState.Block )
                anim.animator.SetBool("blocking", false);
        }

        if (!anim.rootAnimPlaying)
            UsingStates();
        else
            rb.linearVelocity = anim.rootMove/Time.fixedDeltaTime;

    }

    private void Update()
    {
        if (poiseRecover)
        {
            poise -= poiseRecoverRate * Time.deltaTime * health / healthMax;
            
        }
        poise = Mathf.Max(0, poise);
        if (currentState == EnemyBaseState.Dead)
            poise = poiseMax;
        if (poise > poiseMax)
        {
            anim.AnimationPlay("stagger",true);
            poise = 0f;
        }
        player.gameUI.SetEnemyPoise(poise / poiseMax);
    }


    void MoveToPoint()
    {
        if (grounded)
        {
            rb.linearVelocity += agent.desiredVelocity.normalized * Time.deltaTime * speed;
            rb.linearVelocity -= friction * Time.deltaTime * rb.linearVelocity;
            if (rb.linearVelocity.magnitude < 0.5f && currentState == EnemyBaseState.Idle)
                rb.linearVelocity = Vector3.zero;
            transform.forward = Vector3.RotateTowards(transform.forward, lookAtTarget.normalized, 5f * Time.deltaTime, 1);
            anim.animator.SetFloat("speedZ", Vector3.Dot(rb.linearVelocity, transform.forward));
            anim.animator.SetFloat("speedX", Vector3.Dot(rb.linearVelocity, transform.right));
        }
    }

    

    public void TurnOffCollider()
    {
        
        if (currentAttack.playAfter != null)
            currentAttack = currentAttack.playAfter;
        currentAttack.UseValues(weapon);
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
        Attacks attackSwitch = null;
        if (anim.rootAnimPlaying)
            attackSwitch = currentAttack;
        bool mayChange = false;
        biasToThisState = 0f;
        if (state == EnemyBaseState.MatchTheAura || anim.rootAnimPlaying)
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
                    if (attackSwitch == null)
                        attackSwitch = attack1;
                    else if (currentAttack.playAfter != null)
                        attackSwitch = currentAttack.playAfter;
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
                    {
                        state = EnemyBaseState.Block;
                        biasToThisState = 1f;
                    }
                    else if (!inRangeOfAttack || state == EnemyBaseState.Run)
                    {
                        state = EnemyBaseState.Run;
                        if (inRangeOfAttack)
                            currentState = EnemyBaseState.Attacking;
                        attackSwitch = dashAttack;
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
                    if (inRangeOfAttack && state == EnemyBaseState.Run && Vector3.Angle(transform.forward, lookAtTarget) < 15)
                        currentState = EnemyBaseState.Attacking;
                        attackSwitch = dashAttack;
                    willingToChange = true;
                    break;
            }
        }
        if (mayChange && inRangeOfAttack && untilParry == 0)
        {
            state = EnemyBaseState.Attacking;
            biasToThisState = -0.1f;
        }
        if (anim.rootAnimPlaying)
            currentState = state;
        if (willingToChange)
        {
            float willChange = Random.Range(biasToThisState, 1f);
            if (willChange > biasToCurrentState && untilParry == 0)
                currentState = state;
            if (currentState == EnemyBaseState.Attacking && attackSwitch != null)
            {
                if (currentAttack.playAfter != null)
                    anim.animator.SetTrigger("attacking");

                
            }
            else
                anim.animator.ResetTrigger("attacking");
            StartCoroutine(RandomizeAction());
        }
    }

    protected virtual EnemyBaseState OverrideStateSwitch()
    {
        if (untilParry != 0)
            return currentState;
        if (currentState == EnemyBaseState.Idle && ranAction < 0.5f)
        {
            currentAttack = attack1;
            return EnemyBaseState.Attacking;
        }
        else if (currentState == EnemyBaseState.Run && ranAction < 0.9f)
        {
            currentAttack = dashAttack;
            return EnemyBaseState.Attacking;
        }
        
        return currentState;
    }
    protected virtual void UsingStates()
    {
        lookAtTarget = player.transform.position - transform.position;
        lookAtTarget = Vector3.ProjectOnPlane(lookAtTarget, Vector3.up);
        if (anim.rootAnimPlaying)
        {
            anim.setRotation = Vector3.RotateTowards(transform.forward, lookAtTarget.normalized, Time.deltaTime, 1);
            return;
        }
        if (untilParry != 0)
            return;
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
                anim.animator.SetBool("blocking", true);
                if (!anim.rootAnimPlaying)
                    anim.AnimationPlay("block");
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
        if (currentState == EnemyBaseState.Attacking && !anim.rootAnimPlaying)
        {
            if (Vector3.Angle(transform.forward, lookAtTarget) > 15)
            {
                currentState = EnemyBaseState.Idle;
                UsingStates();
                return;
            }
            anim.AnimationPlay(currentAttack.UseValues(weapon), true);
        }
        
        
        if (anim.rootAnimPlaying)
            return;
    }

    protected void OnTriggerEnter(Collider other)
    {
        lookAtTarget = player.transform.position - transform.position;
        Debug.Log(Vector3.Angle(transform.forward, lookAtTarget.normalized));
        if (currentState == EnemyBaseState.Dead)
            return;

        if (other.GetComponent<Weapon>() != null)
        {
            Weapon weapon = other.GetComponent<Weapon>();
            health -= currentState != EnemyBaseState.Block ? weapon.damageDealt : weapon.damageDealt / 4;
            poise += currentState != EnemyBaseState.Block ? weapon.poiseDealt : weapon.poiseDealt / 2;
            if (currentState == EnemyBaseState.Block && Vector3.Angle(transform.forward, lookAtTarget.normalized) < 15f)
            {
                AudioClipTemp.PlayAudio(block, transform.position);
                if (untilParry > Random.Range(1, 3))
                {
                    anim.AnimationPlay("shove", true);
                    AudioClipTemp.PlayAudio(parry, transform.position);
                    glareParticles.Emit(1);
                    parryParticles.Emit(20);
                    weapon.hitParticle.Emit(20);
                    StartCoroutine(FighterPlayerManager.OverTheTopEffects());
                    currentState = EnemyBaseState.Attacking;
                    currentAttack = attack1;
                    untilParry = 0;
                    player.anim.AnimationPlay("hit", true);
                    anim.animator.SetBool("blocking", false);
                    player.state = PlayerState.Hurt;
                    player.Parried();
                }
                else
                {
                    anim.AnimationPlay("blockHit", true);
                    anim.animator.SetBool("blocking", true);
                    Debug.Log(untilParry);
                    untilParry++;
                    player.Parried();
                }
            }
            else if (!anim.rootAnimPlaying)
            {
                anim.AnimationPlay("hit", true);
                currentState = EnemyBaseState.Hit;
                weapon.hitParticle.Emit(1);
            }
            player.gameUI.SetEnemyHealth(health / healthMax);

            if (poiseCoroutine != null)
                StopCoroutine(poiseCoroutine);
            poiseCoroutine = StartCoroutine(PoiseGoDown());
            if (parryCoroutine != null)
                StopCoroutine(parryCoroutine);
            parryCoroutine = StartCoroutine(ResetParry());
            rb.linearVelocity += Vector3.Project(player.transform.position - transform.position, Vector3.up).normalized * 5;
            if (health < 0)
            {
                currentState = EnemyBaseState.Dead;
                anim.AnimationPlay("death", true);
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

    public IEnumerator PoiseGoDown()
    {
        poiseRecover = false;
        try
        {
            yield return new WaitForSeconds(poiseRecoverSpeed);
            poiseRecover = true;
        }
        finally {}
    }

    protected IEnumerator ResetParry()
    {
        try
        {
            yield return new WaitForSeconds(1f);
            untilParry = 0;
        }
        finally { }
    }

    protected IEnumerator GoToNextScene()
    {
        yield return new WaitForSeconds(13f);
        int sceneLoading = SceneManager.GetActiveScene().buildIndex + 1;
        if (sceneLoading < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(sceneLoading);
        else
            SceneManager.LoadScene(0);
    }

    public void Parried()
    {
        if (poiseCoroutine != null)
            StopCoroutine(poiseCoroutine);
        poiseCoroutine = StartCoroutine(PoiseGoDown());
    }
}
public enum EnemyBaseState
{
    Idle,
    MatchTheAura,
    Attacking,
    SlowlyWalkingUp,
    Run,
    Block,
    PoiseBroken,
    Dead,
    DisrespectTheDead,
    Overidden,
    Hit
}

[System.Serializable]
public class Combo
{
    Attacks[] attacksInCombo;
    float cooldownTime;
    public bool onCoolDown;
    public Combo(Attacks[] attacksSet, float cooldownSet) 
    {
        attacksInCombo = attacksSet;
        cooldownTime = cooldownSet;

    }
    public IEnumerator CoolDown()
    {
        onCoolDown = true;
        yield return new WaitForSeconds(cooldownTime);
        onCoolDown = false;
    }
}

