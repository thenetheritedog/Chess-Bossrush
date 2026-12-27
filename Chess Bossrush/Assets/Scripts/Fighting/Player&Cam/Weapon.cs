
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


    }

}


[System.Serializable]
public class Attacks
{
    public string animation;
    public float damage;
    public float poiseDamage;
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

[System.Serializable]

public class Combo
{
    public Attacks[] attacksInCombo;
    public float cooldownTime;
    public bool onCoolDown;
    public float tooClose;
    public float tooFar;
    public EnemyBaseState onlyStateAllowed;

    public IEnumerator CoolDown()
    {
        onCoolDown = true;
        yield return new WaitForSeconds(cooldownTime);
        onCoolDown = false;
    }

    public int UpdateCombo(int atkUpdate)
    {
        atkUpdate += 1;
        if (atkUpdate < attacksInCombo.Length)
        {
            return atkUpdate;
        }
        Debug.Log("ComboEnded");
        return 0;
        
    }


    public bool Conditions(float distance, EnemyBaseState currentState)
    {
        bool inRange = distance < tooFar && distance > tooClose;
        bool matchesState = onlyStateAllowed.HasFlag(currentState);
        
        return inRange && !onCoolDown && matchesState;
    }
}