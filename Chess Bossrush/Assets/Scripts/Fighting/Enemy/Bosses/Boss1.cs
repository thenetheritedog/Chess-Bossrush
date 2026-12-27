using UnityEngine;


public class Boss1 : Enemy
{


    enum BossStates
    {
        None,
        DashBack,

    }

    [SerializeField] BossStates bossState = BossStates.None;

    

    protected override EnemyBaseState OverrideStateSwitch()
    {
        base.OverrideStateSwitch();
        if (currentState == EnemyBaseState.SlowlyWalkingUp && distanceToPlayer <= 3f && ranAction < distanceToPlayer - 2)
        {
            bossState = BossStates.None;
            return EnemyBaseState.Attacking;
        }
        else if (distanceToPlayer <= (Vector3.Angle(transform.forward, lookAtTarget) < 90 ? 1f : 2f) && ranAction < .05f && currentState != EnemyBaseState.Attacking)
        {
            bossState = BossStates.DashBack;
            return 0;
        }
        else
            bossState = BossStates.None;
        if (currentState == 0)
            return EnemyBaseState.Idle;
        else
            return currentState;
    }

   
    protected override void DoingOverrideStates()
    {
        base.DoingOverrideStates();
        switch (bossState)
        {
            case BossStates.DashBack:
                transform.forward = -lookAtTarget;
                anim.AnimationPlay("dodge", true);
                currentState = EnemyBaseState.Run;
                break;
        }

    }

    
}
