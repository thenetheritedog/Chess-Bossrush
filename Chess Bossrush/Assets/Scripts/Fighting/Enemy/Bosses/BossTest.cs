


using UnityEngine;

public class BossTest : Enemy
{
    [SerializeField] Attacks attack3;
    [SerializeField] Attacks attack4;
    [SerializeField] Attacks attack5;

    protected override void SetUpAllAttackFowarding()
    {
        base.SetUpAllAttackFowarding();
        attack2.playAfter = attack3;
        attack3.playAfter = attack4;
        attack4.playAfter = attack5;
    }
}

