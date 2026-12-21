
using System.Collections;
using UnityEngine;


public class Weapon : MonoBehaviour
{
    public float damageDealt;
    public float poiseDealt;


    public ParticleSystem parryParticle;
    public ParticleSystem parryParticle2;

    


    FighterPlayerManager player;
    Enemy enemy;


    public ParticleSystem hitParticle;

    
    

    void Start()
    {
        player = transform.root.GetComponent<FighterPlayerManager>();
        if (player != null)
        {
            player.weapon = this;
        }
        else
        {
            enemy = transform.root.GetComponent<Enemy>();
            enemy.weapon = this;
        }

        hitParticle = GetComponent<ParticleSystem>();
    }

}


[System.Serializable]
public class Attacks
{
    public string animation;
    public float damage;
    public float poiseDamage;
    public Attacks playAfter;
    public float cooldownTime;
    public bool grab;
    public bool onCoolDown = false;


    Attacks(string animationPlay, float damageAmount, float poiseDamageAmount, float cooldownSet = 0f, bool grabSet = false)
    {
        animation = animationPlay;
        damage = damageAmount;
        poiseDamage = poiseDamageAmount;
        grab = grabSet;
        cooldownTime = cooldownSet;
    }

    public string UseValues(Weapon weapon)
    {
        weapon.damageDealt = damage;
        weapon.poiseDealt = poiseDamage;

        return animation;
    }

    
}