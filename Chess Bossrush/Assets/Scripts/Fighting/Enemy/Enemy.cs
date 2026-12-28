
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour, IDataPersistence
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

    
    [SerializeField] protected Combo[] combos;
    
    [SerializeField] int currentAttackInCombo;
    protected Combo currentCombo;
    protected Attacks currentAttack;

    protected FighterPlayerManager player;
    public AnimationManager anim;
    protected NavMeshAgent agent;
    protected Rigidbody rb;





    bool grounded;

    protected bool poiseRecover = true;
    protected bool willingToChange = true;

    protected int untilParry = 0;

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
        agent.updatePosition = true;
        agent.updateRotation = true;
        agent.autoBraking = true;
        agent.stoppingDistance = distanceUntilHit;
        DataPersitenceManager.instance.SetUpNewScene();
    }
    void FixedUpdate()
    {
        grounded = GroundCheck();

        agent.nextPosition = transform.position;
        lookAtTarget = player.transform.position - transform.position;

        distanceToPlayer = lookAtTarget.magnitude;

        if (currentState == EnemyBaseState.Dead)
        {
            rb.linearVelocity = anim.rootMove/Time.fixedDeltaTime;
            poise = poiseMax;
            return;
        }
        

        if (!agent.pathPending)
            agent.SetDestination(whatIsTheNextPoint);

        if (!grounded)
            rb.linearVelocity += Physics.gravity * Time.deltaTime;
        else
        {
            SwitchStates();
            if (currentState != EnemyBaseState.Block)
                anim.animator.SetBool("blocking", false);
        }
        UsingStates();
    }
    private void Update()
    {
        if (currentState == EnemyBaseState.Dead)
            return;
        if (poiseRecover)
        {
            poise -= poiseRecoverRate * Time.deltaTime * health / healthMax;

        }
        poise = Mathf.Max(0, poise);
        
        if (poise > poiseMax)
        {
            anim.AnimationPlay("stagger", true);
            poise = 0f;
            currentState = EnemyBaseState.PoiseBroken;
        }
        player.gameUI.SetEnemyPoise(poise / poiseMax);
        if (currentState == EnemyBaseState.Attacking && anim.newAnimationPlaying)
        {
            currentAttack = GiveNewAttackState();
        }
        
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
        if (currentState == EnemyBaseState.Attacking)
            return;
        EnemyBaseState state = OverrideStateSwitch();
        bool mayChange = state == EnemyBaseState.Attacking;
        biasToThisState = 0f;
        if (state == EnemyBaseState.MatchTheAura)
            biasToThisState = 1f;

        if (state != 0 || state != EnemyBaseState.Attacking)
        {
            switch (player.state)
            {
                case PlayerState.Idle:
                case PlayerState.SlowWalkUp:
                    if (state != EnemyBaseState.Run)
                        state = ranAction < .2f ? EnemyBaseState.Idle : EnemyBaseState.SlowlyWalkingUp;
                    else if (distanceToPlayer > distanceUntilHit)
                        state = EnemyBaseState.Idle;
                    mayChange = true;                    
                    break;
                case PlayerState.AuraFarmWalkHorizontal:
                    if (state != EnemyBaseState.Run && distanceToPlayer < distanceUntilHit)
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
                    else 
                        state = EnemyBaseState.Run;
                    break;
                case PlayerState.Dead:
                    state = EnemyBaseState.DisrespectTheDead;
                    currentState = state;
                    break;
                case PlayerState.PoiseBroken:
                case PlayerState.Hurt:
                    if (distanceToPlayer < distanceUntilHit)
                        mayChange = true;
                    else
                        state = EnemyBaseState.Run;
                    biasToThisState = 1f;
                    break;
                default:
                    state = EnemyBaseState.Run;
                    if (currentState == EnemyBaseState.Run && Vector3.Angle(transform.forward, lookAtTarget) < 15)
                        willingToChange = true;
                        mayChange = true;
                    break;
            }
            

        }
        if (willingToChange)
        {
            currentCombo = null;
            float willChange = Random.Range(biasToThisState, 1f);
            if (willChange > biasToCurrentState && untilParry == 0)
            {
                if (mayChange && ranAction > 0.6f)
                    AttackSwitching();
                else
                    currentState = state;
            }
            StartCoroutine(RandomizeAction());
        }
    }
    protected virtual EnemyBaseState OverrideStateSwitch()
    {
        return currentState;
    }
    protected virtual void AttackSwitching()
    {
        currentCombo = null;
        List<Combo> combosAllowed = new List<Combo>();
        foreach (Combo combo in combos)
        {
            if (combo.Conditions(distanceToPlayer, currentState))
                combosAllowed.Add(combo);
            Debug.Log($"Current Combo amount that should happen is {combosAllowed.Count} :3");
        }
        if (combosAllowed.Count > 0 && Vector3.Angle(transform.forward, lookAtTarget) < 15)
        {
            currentCombo = combosAllowed[Random.Range(0, combosAllowed.Count)];
            currentState = EnemyBaseState.Attacking;
            anim.newAnimationPlaying = false;
            anim.AnimationPlay(currentCombo.attacksInCombo[0].UseValues(weapon), true);
            Debug.Log(currentCombo.attacksInCombo[0].animation);
        }

        currentAttackInCombo = -1;

    }
    protected Attacks GiveNewAttackState()
    {
        Combo comboChange = currentCombo;
        if (comboChange is null)
            return null;
        if (anim.newAnimationPlaying)
        {
            currentAttackInCombo++;
            if (currentAttackInCombo == currentCombo.attacksInCombo.Length)
            {
                currentState = EnemyBaseState.Idle;
                StartCoroutine(currentCombo.CoolDown());
                currentCombo = null;
                currentAttackInCombo = -1;
                Debug.Log("ComboOver");
                return null;
            }
            anim.newAnimationPlaying = false;
        }

        currentCombo = comboChange;
        if (currentAttackInCombo < 0)
            return comboChange.attacksInCombo[0];
        return comboChange.attacksInCombo[currentAttackInCombo];
    }
    protected virtual void UsingStates()
    {
        lookAtTarget = player.transform.position - transform.position;
        lookAtTarget = Vector3.ProjectOnPlane(lookAtTarget, Vector3.up);
        if (anim.rootAnimPlaying)
        {
            float changeOfRotation = currentState == EnemyBaseState.Hit ? Time.deltaTime : Time.deltaTime * 6f;
            anim.setRotation = Vector3.RotateTowards(transform.forward, lookAtTarget.normalized, Time.deltaTime, 1f);
            rb.linearVelocity = anim.rootMove/Time.fixedDeltaTime;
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
        }
        
        if (anim.rootAnimPlaying)
            return;
    }
    protected void OnTriggerEnter(Collider other)
    {
        lookAtTarget = player.transform.position - transform.position;
        
        if (currentState == EnemyBaseState.Dead)
            return;

        if (other.GetComponent<Weapon>() != null)
        {
            Weapon weaponOther = other.GetComponent<Weapon>();
            health -= currentState != EnemyBaseState.Block ? weaponOther.damageDealt : weaponOther.damageDealt / 4;
            poise += currentState != EnemyBaseState.Block ? weaponOther.poiseDealt : weaponOther.poiseDealt / 2;
            if (currentState == EnemyBaseState.Block && Vector3.Angle(transform.forward, lookAtTarget.normalized) < 15f)
            {
                AudioClipTemp.PlayAudio(block, transform.position);
                if (untilParry > Random.Range(1, 3))
                {
                    anim.AnimationPlay("shove", true);
                    AudioClipTemp.PlayAudio(parry, transform.position);
                    glareParticles.Emit(1);
                    parryParticles.Emit(20);
                    weaponOther.hitParticle.Emit(20);
                    StartCoroutine(FighterPlayerManager.OverTheTopEffects());
                    currentState = EnemyBaseState.Attacking;
                    currentCombo = combos[2];
                    currentAttackInCombo = -2;
                    currentAttack = currentCombo.attacksInCombo[0];
                    currentAttack.UseValues(weapon);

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
                    
                    untilParry++;
                    player.Parried();
                    weaponOther.hitParticle.Emit(20);
                }
                other.enabled = false;
            }
            else
            {
                if (!weapon.GetComponent<Collider>().enabled || anim.animator.GetBool("blocking"))
                {
                    anim.AnimationPlay("hit", true);
                    currentState = EnemyBaseState.Hit;
                }
                AudioClipTemp.PlayAudio(hit, transform.position);
                weapon.hitParticle.Emit(40);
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
        DataPersitenceManager.instance.NewGame();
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
    public void LoadData(GameData data)
    {
        health = data.healthBoss * healthMax;
        Debug.Log(health);
        poise = data.poiseBoss * poiseMax;
        if (player == null)
            player = FindAnyObjectByType<FighterPlayerManager>();
        player.gameUI.SetEnemyHealth(health/healthMax);
    }
    public void SaveData(ref GameData data)
    {
        data.healthBoss = health/healthMax;
        data.poiseBoss = poise/poiseMax;
        data.currentFight = SceneManager.GetActiveScene().buildIndex;
    }
}

[Flags]
public enum EnemyBaseState
{
    Idle= 1 << 0,
    MatchTheAura= 1 << 1,
    Attacking= 1 << 2,
    SlowlyWalkingUp= 1 << 3,
    Run= 1 << 4,
    Block= 1 << 5,
    PoiseBroken= 1 << 6,
    Dead= 1 << 7,
    DisrespectTheDead= 1 << 8,
    Hit = 1 << 9,
}



