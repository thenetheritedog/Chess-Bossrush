using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Weapon : MonoBehaviour
{
    public float damageDealt;
    public float poiseDealt;


    public ParticleSystem parryParticle;
    public ParticleSystem parryParticle2;

    


    FighterPlayerManager player;
    Enemy enemy;
    Collider attackCollider;
    AnimationManager anim;

    public ParticleSystem hitParticle;

    
    

    void Start()
    {

        player = transform.root.GetComponent<FighterPlayerManager>();
        if (player != null)
        {
            player.weapon = this;
            anim = player.anim;
        }
        else
        {
            enemy = transform.root.GetComponent<Enemy>();
            enemy.weapon = this;
            anim = enemy.anim;
        }
        attackCollider = GetComponent<Collider>();
        hitParticle = GetComponent<ParticleSystem>();
        
        
    }



  

    public void AttackBehavior()
    {
        StopAllCoroutines();
        bool crossfade = false;
        if (player.currentAttack.playAfter != null)
        {
            crossfade = true;
            player.currentAttack = player.currentAttack.playAfter;
        }
        anim.animator.SetFloat("parryAmount", -0.2f);
        if (player.state == PlayerState.Running)
            anim.AnimationPlay("dashAttack", true);
        if (anim.animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.8f && !anim.rootAnimPlaying)
            if (crossfade)
            anim.AnimationPlay(player.currentAttack.UseValues(this));
        
        player.state = PlayerState.Attack;

    }

    

}
[System.Serializable]
public class Attacks
{
    public string animation;
    public float damage;
    public float poiseDamage;
    public Attacks playAfter;
    public bool grab;
    Attacks(string animationPlay, float damageAmount, float poiseDamageAmount, bool grabSet = false)
    {
        animation = animationPlay;
        damage = damageAmount;
        poiseDamage = poiseDamageAmount;
        grab = grabSet;

    }

    public string UseValues(Weapon weapon)
    {
        weapon.damageDealt = damage;
        weapon.poiseDealt = poiseDamage;
        return animation;
    }
}