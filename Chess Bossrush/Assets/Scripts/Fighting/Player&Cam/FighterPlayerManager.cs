using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class FighterPlayerManager : MonoBehaviour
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

    float health;
    float poise = 0;

    bool poiseRecover = true;

    public PlayerState state;
    void Awake()
    {
        Time.fixedDeltaTime = 1 / 60f;
        Application.targetFrameRate = 60;
        cam = FindAnyObjectByType<CameraManager>();
        move = GetComponent<PlayerMovement>();
        anim = GetComponent<AnimationManager>();
        health = healthMax;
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
        poise = Mathf.Clamp(poise,0,poiseMax);
        gameUI.SetPlayerPoise(poise / poiseMax);
    }

    public void TurnOnCollider()
    {
        weapon.GetComponent<Collider>().enabled = true;
    }

    public void TurnOffCollider()
    {
        weapon.GetComponent<Collider>().enabled = false;
    }

    public void BlockingNow()
    {
        state = PlayerState.Block;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Enemy>() != null)
        {
            return;
        }
        if (other.transform.root.gameObject.GetComponent<Enemy>() != null && state != PlayerState.Dodge)
        {
            Enemy enemy = other.transform.root.gameObject.GetComponent<Enemy>();
            move.rb.linearVelocity = Vector3.Project(other.transform.position - transform.position, Vector3.up).normalized * 5;
            if (state == PlayerState.Parry)
            {
                anim.animator.SetFloat("parryAmount", -.2f);
                StartCoroutine(OverTheTopEffects());
                overTheTop.weight = 1f;
                AudioClipTemp.PlayAudio(parry, transform.position);
                weapon.parryParticle.Emit(25);
                weapon.parryParticle2.Emit(1);
                poise += enemy.poiseDealt / 3;
                enemy.poise += enemy.poiseDealt / 3;
                poise = Mathf.Clamp(poise, 0, poiseMax);


            }
            else if (state == PlayerState.Block)
            {
                anim.AnimationPlay("blockHit", false);
                AudioClipTemp.PlayAudio(block, transform.position);
                health -= enemy.damageDealt / 2;
                poise += enemy.poiseDealt / 2;
            }
            else
            {
                AudioClipTemp.PlayAudio(hit,transform.position);
                health -= enemy.damageDealt;
                poise += enemy.poiseDealt;
                state = PlayerState.Hurt;
                anim.AnimationPlay("hit", true);
            }

            gameUI.SetPlayerHealth(health / healthMax);
            StartCoroutine(PoiseGoDown());
            

            if (health < 0)
            {
                if (state == PlayerState.Dead)
                    return;
                anim.AnimationPlay("death", true);
                StartCoroutine(GoBackToMenu());
                state = PlayerState.Dead; 
            }
            else if (poise > poiseMax)
            {
                anim.AnimationPlay("stagger", true);
                state = PlayerState.PoiseBroken;
                poise = 0;
            }
        }
    }


    public IEnumerator GoBackToMenu()
    {
        yield return new WaitForSeconds(14f);
        SceneManager.LoadScene(0);
    }

    IEnumerator PoiseGoDown()
    {
        poiseRecover = false;
        yield return new WaitForSeconds(1f);
        poiseRecover = true;
    }

    public static IEnumerator OverTheTopEffects()
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(0.05f);
        Time.timeScale = 1f;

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