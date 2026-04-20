using System.Collections;
using UnityEngine;

public class EasyEnemy : EnemyLogic
{
    #region ChaseState
    
    protected override void OnChaseState()
    {
        base.OnChaseState();
        animationManager.PlayAnimation("chaseAnimation");
        CancelInvoke(nameof(Shoot));
    }
    
    #endregion

    #region ShootState
    
    protected override void OnShootState()
    {
        base.OnShootState();
        if(isShootStateOnCooldown) return;
        CancelInvoke(nameof(Shoot));
        InvokeRepeating(nameof(Shoot), 0, cooldownOnShooting);
    }
    
    #endregion
}