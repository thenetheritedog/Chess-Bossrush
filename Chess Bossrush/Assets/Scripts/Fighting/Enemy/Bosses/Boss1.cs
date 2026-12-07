using UnityEngine;

public class Boss1 : Enemy
{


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
            animator.SetBool("attacks", currentState == EnemyBaseState.Attacking);
            StartCoroutine(RandomizeAction());
        }
    }

    protected override EnemyBaseState OverrideStateSwitch()
    {
        if (currentState == EnemyBaseState.SlowlyWalkingUp && distanceToPlayer <= 7f && ranAction < distanceToPlayer / 14f)
        {
            bossState = BossStates.SupriseDash;
            Debug.Log(distanceToPlayer);
            return EnemyBaseState.Overidden;
        }
        else if (distanceToPlayer <= (Vector3.Angle(transform.forward, lookAtTarget) < 90 ? 1f : 2f) && ranAction < .1f)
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
                AnimationPlay("dashAttack", true);
                break;
            case BossStates.DashBack:
                transform.forward = -lookAtTarget;
                AnimationPlay("dodge", true);
                currentState = EnemyBaseState.Run;
                break;
        }

    }
    
}
