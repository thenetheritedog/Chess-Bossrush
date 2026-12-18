using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class Boss1 : Enemy
{
    [SerializeField] Attacks attack3;

    enum BossStates
    {
        None,
        DashBack,
        SupriseDash
    }

    [SerializeField] BossStates bossState = BossStates.None;


    protected override void SwitchStates()
    {
        base.SwitchStates();
        if (willingToChange)
        {
            anim.animator.SetBool("attacks", currentState == EnemyBaseState.Attacking);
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
                anim.AnimationPlay(attack3.UseValues(weapon),true);
                break;
            case BossStates.DashBack:
                transform.forward = -lookAtTarget;
                anim.AnimationPlay("dodge", true);
                currentState = EnemyBaseState.Run;
                break;
        }

    }

    
}
