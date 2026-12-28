using System.Collections;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class FighterPlayerManager : MonoBehaviour, IDataPersistence
{
    public CameraManager cam { get; private set; }
    public PlayerMovement move { get; private set; }

    public AnimationManager anim { get; private set; }

    public Weapon weapon;

    public InGameUI gameUI;

    [SerializeField] AudioClip parry;
    [SerializeField] AudioClip block;
    [SerializeField] AudioClip hit;

    [SerializeField] float healthMax;
    [SerializeField] float poiseMax;

    [SerializeField] Volume overTheTop;

    [Header("Attacks")]
    [SerializeField] Attacks dashAttack;
    [SerializeField] Combo[] combos;
    public Attacks currentAttack;
    [SerializeField] Combo currentCombo;
    [SerializeField] int attackOnInCombo;

    float health;
    float poise = 0;
    float parryTime = 12 / 60f;

    bool poiseRecover = true;


    public PlayerState state;

    Coroutine parryCorutine;
    Coroutine stopBlockingCorutine;
    Coroutine recoverCourtine;
    void Awake()
    {
        Time.fixedDeltaTime = 1 / 60f;
        Application.targetFrameRate = 60;
        cam = FindAnyObjectByType<CameraManager>();
        move = GetComponent<PlayerMovement>();
        anim = GetComponent<AnimationManager>();
        
    }
    private void Update()
    {
        if (Time.timeScale != 1f)
            overTheTop.weight += Time.deltaTime * 15;
        else
            overTheTop.weight -= Time.deltaTime * 5;
        overTheTop.weight = Mathf.Clamp01(overTheTop.weight);
        if (poiseRecover)
            poise -= 4f * Time.deltaTime;
        poise = Mathf.Clamp(poise, 0, poiseMax);
        gameUI.SetPlayerPoise(poise / poiseMax);


        anim.animator.SetBool("grounded", move.grounded);
        if (!move.grounded && state != PlayerState.Dead)
        {
            anim.RemoveRootMotion();
        }

    }
    public void Parry(bool hold)
    {
        if (state == PlayerState.Dead)
            return;

        if (hold && move.grounded && (!anim.rootAnimPlaying || anim.animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f))
        {
            if (parryCorutine != null)
                StopCoroutine(parryCorutine);

            if (stopBlockingCorutine != null)
                StopCoroutine(stopBlockingCorutine);
            parryCorutine = StartCoroutine(ParryAmount());

            state = PlayerState.Parry;
            anim.AnimationPlay("parry", false);
            anim.animator.SetFloat("parryAmount", parryTime * 5);
            anim.animator.SetBool("blocking", true);
            parryTime -= 0.04f;
        }
        else
            stopBlockingCorutine = StartCoroutine(StopBlocking());

    }
    public void Parried()
    {
        poise += currentAttack.poiseDamage / 4;
        poise = Mathf.Clamp(poise, 0, poiseMax);
        if (recoverCourtine != null)
            StopCoroutine(recoverCourtine);
        recoverCourtine = StartCoroutine(PoiseGoDown());
    }
    public void AttackBehavior()
    {

        if (state == PlayerState.Dead)
            return;
        StopAllCoroutines();
        bool crossfade = false;

        if (anim.rootAnimPlaying)
        {
            if (anim.newAnimationPlaying)
                attackOnInCombo = currentCombo.UpdateCombo(attackOnInCombo);
            anim.newAnimationPlaying = false;
            anim.animator.SetTrigger("attacking");
        }
        else
        {
            attackOnInCombo = 0;
            currentCombo = combos[0];
        }

        if (anim.nextAttackAllowed)
            crossfade = true;
        if (state == PlayerState.Running || state == PlayerState.Dodge)
        {
            currentCombo = combos[1];
            attackOnInCombo = 0;
        }
        currentAttack = currentCombo.attacksInCombo[attackOnInCombo];
        anim.animator.SetFloat("parryAmount", -0.2f);
        parryTime = 1 / 5f;
        
        if (!anim.rootAnimPlaying || crossfade)
        {
            anim.AnimationPlay(currentAttack.UseValues(weapon), true, crossfade ? .05f : 0f);
            anim.nextAttackAllowed = false;
        }


        state = PlayerState.Attack;

    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.GetComponent<Weapon>() == null || state == PlayerState.Dead)
            return;
        if (other.transform.root.gameObject.GetComponent<Enemy>() != null && state != PlayerState.Dodge)
        {
            Weapon weaponEnemy = other.gameObject.GetComponent<Weapon>();
            Enemy enemy = weaponEnemy.transform.root.gameObject.GetComponent<Enemy>();
            move.rb.linearVelocity = Vector3.Project(transform.position - other.transform.position, Vector3.up).normalized * 5;
            if (state == PlayerState.Parry)
            {
                anim.animator.SetFloat("parryAmount", -.2f);
                StartCoroutine(OverTheTopEffects());
                overTheTop.weight = 1f;
                AudioClipTemp.PlayAudio(parry, transform.position);
                weapon.parryParticle.Emit(25);
                weapon.parryParticle2.Emit(1);
                poise += weaponEnemy.poiseDealt / 3;
                enemy.poise += weaponEnemy.poiseDealt / 3;
                poise = Mathf.Clamp(poise, 0, poiseMax);
                enemy.Parried();

            }
            else if (state == PlayerState.Block)
            {
                anim.AnimationPlay("blockHit", false);
                AudioClipTemp.PlayAudio(block, transform.position);
                health -= weaponEnemy.damageDealt / 2;
                poise += weaponEnemy.poiseDealt / 2;
                weaponEnemy.hitParticle.Emit(70);
            }
            else
            {
                AudioClipTemp.PlayAudio(hit, transform.position);
                health -= weaponEnemy.damageDealt;
                poise += weaponEnemy.poiseDealt;
                weaponEnemy.hitParticle.Emit(70);
                state = PlayerState.Hurt;
                anim.AnimationPlay("hit", true);
            }

            gameUI.SetPlayerHealth(health / healthMax);
            if (recoverCourtine != null)
                StopCoroutine(recoverCourtine);
            recoverCourtine = StartCoroutine(PoiseGoDown());


            if (health < 0)
            {
                anim.AnimationPlay("death", true);
                if (!Timer.timerInstance.stopTime)
                {
                    Timer.timerInstance.StopTimer();
                }
                StartCoroutine(GoBackToMenu());
                state = PlayerState.Dead;
            }
            else if (poise > poiseMax)
            {
                anim.AnimationPlay("stagger", true);
                state = PlayerState.PoiseBroken;
                poise = 0;
            }
            other.enabled = false;
        }
    }
    public IEnumerator GoBackToMenu()
    {
        yield return new WaitForSeconds(14f);
        DataPersitenceManager.instance.NewGame();
        SceneManager.LoadScene(0);
    }
    IEnumerator PoiseGoDown()
    {
        poiseRecover = false;
        try
        {
            yield return new WaitForSeconds(1f);
            poiseRecover = true;
        }
        finally { }
    }
    IEnumerator StopBlocking()
    {
        anim.animator.SetBool("blocking", false);
        try
        {
            yield return new WaitForSeconds(1f);
            anim.animator.SetFloat("parryAmount", 1f);
            parryTime = .2f;
        }
        finally { }
    }
    IEnumerator ParryAmount()
    {
        try
        {
            yield return new WaitForSeconds(parryTime);
            state = PlayerState.Block;
        }
        finally { }
    }
    public static IEnumerator OverTheTopEffects()
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(0.05f);
        Time.timeScale = 1f;

    }
    public void LoadData(GameData data)
    {
        Debug.Log(data.healthBoss);
        Debug.Log(data.healthPlayer);
        health = data.healthPlayer * healthMax;
        poise = data.poisePlayer * poiseMax;
        gameUI.SetPlayerHealth(health / healthMax);
    }
    public void SaveData(ref GameData data)
    {
        data.healthPlayer = health / healthMax;
        data.healthBoss = poise / poiseMax;
    }
}
public enum PlayerState
{
    Idle,
    SlowWalkUp,
    AuraFarmWalkHorizontal,
    Running,
    Attack,
    Dodge,
    Parry,
    Block,
    PoiseBroken,
    Dead,
    Hurt
}