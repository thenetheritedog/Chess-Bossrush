using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Weapon : MonoBehaviour
{
    public float damageDealt;
    public float poiseDealt;

    public ParticleSystem parryParticle;
    public ParticleSystem parryParticle2;

    FighterPlayerManager player;
    Collider attackCollider;

    ParticleSystem hitParticle;
    

    void Start()
    {
        player = FindAnyObjectByType<FighterPlayerManager>();
        attackCollider = GetComponent<Collider>();
        hitParticle = GetComponent<ParticleSystem>();
        player.weapon = this;
    }

    public void Parry(bool hold)
    {

        if (hold && player.move.grounded && !player.anim.rootAnimPlaying)
        {
            StopAllCoroutines();
            player.state = PlayerState.Parry;
            player.anim.AnimationPlay("parry", false);
            player.anim.animator.SetFloat("parryAmount", player.anim.animator.GetFloat("parryAmount") + 0.2f);
            player.anim.animator.SetBool("blocking", true);
        }
        else
            StartCoroutine(StopBlocking());

    }
    

    private void OnTriggerEnter(Collider other)
    {
        hitParticle.Emit(20);
    }

    IEnumerator StopBlocking()
    {
        player.anim.animator.SetBool("blocking", false);
        yield return new WaitForSeconds(1f);
        player.anim.animator.SetFloat("parryAmount", -0.2f);
    }

    public void AttackBehavior()
    {
        StopAllCoroutines();
        player.anim.animator.SetFloat("parryAmount", -0.2f);
        if (player.state == PlayerState.Running)
            player.anim.AnimationPlay("dashAttack", true);
        else if (player.state != PlayerState.Attack && !player.anim.rootAnimPlaying)
            player.anim.AnimationPlay("attack1", true);
        else
            StartCoroutine(AttackForNextAnimation());
        player.state = PlayerState.Attack;
        ;

    }

    IEnumerator AttackForNextAnimation()
    {
        player.anim.animator.SetBool("attacks", true);
        player.anim.animator.SetTrigger("attacking");
        yield return new WaitForSeconds(1f);
        player.anim.animator.ResetTrigger("attacking");
        player.anim.animator.SetBool("attacks", false);
    }

}
