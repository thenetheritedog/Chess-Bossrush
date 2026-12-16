using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class Boss1 : Enemy
{
    [SerializeField] Attacks attack3;
    [SerializeField] ParticleSystem parryParticles;
    [SerializeField] ParticleSystem glareParticles;
    enum BossStates
    {
        None,
        DashBack,
        SupriseDash
    }

    [SerializeField] BossStates bossState = BossStates.None;

    protected override void SetUpAllAttackFowarding()
    {
        base.SetUpAllAttackFowarding();
        attack2.playAfter = attack3;
    }
    protected override void SwitchStates()
    {
        base.SwitchStates();
        if (willingToChange)
        {
            animator.SetBool("attacks", currentState == EnemyBaseState.Attacking);
            StartCoroutine(RandomizeAction());
        }
    }

    protected override EnemyBaseState OverrideStateSwitch()
    {
        base.OverrideStateSwitch();
        if (currentState == EnemyBaseState.SlowlyWalkingUp && distanceToPlayer <= 3f && ranAction < distanceToPlayer - 2)
        {
            bossState = BossStates.SupriseDash;
            return EnemyBaseState.Attacking;
        }
        else if (distanceToPlayer <= (Vector3.Angle(transform.forward, lookAtTarget) < 90 ? 1f : 2f) && ranAction < .05f && currentState != EnemyBaseState.Attacking)
        {
            bossState = BossStates.DashBack;
            return EnemyBaseState.Overidden;
        }
        else
            bossState = BossStates.None;
        if (currentState == EnemyBaseState.Overidden)
            return EnemyBaseState.Idle;
        else
            return currentState;
    }


    protected override void DoingOverrideStates()
    {
        base.DoingOverrideStates();
        switch (bossState)
        {
            case BossStates.SupriseDash:
                transform.forward = lookAtTarget;
                AnimationPlay(attack3.UseValues(this),true);
                break;
            case BossStates.DashBack:
                transform.forward = -lookAtTarget;
                AnimationPlay("dodge", true);
                currentState = EnemyBaseState.Run;
                break;
        }

    }

    protected override void OnTriggerEnter(Collider other)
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
                if (untilParry > Random.Range(1,3) )
                {
                    AnimationPlay("shove",true);
                    AudioClipTemp.PlayAudio(parry, transform.position);
                    glareParticles.Emit(1);
                    parryParticles.Emit(20);
                    StartCoroutine(FighterPlayerManager.OverTheTopEffects());
                    currentState = EnemyBaseState.Attacking;
                    currentAttack = attack1;
                    untilParry = 0;
                    player.anim.AnimationPlay("hit",true);
                    animator.SetBool("blocking", false);
                    player.state = PlayerState.Hurt;
                }
                else
                {
                    AnimationPlay("blockHit", true);
                    animator.SetBool("blocking",true);
                    Debug.Log(untilParry);
                    untilParry++;
                }
            }
            else if (!rootAnimPlaying)
            {
                AnimationPlay("hit",true);
                currentState = EnemyBaseState.Hit;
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
                AnimationPlay("death", true);
                StartCoroutine(GoToNextScene());
            }
        }
    }
}
