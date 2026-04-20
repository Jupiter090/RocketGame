using UnityEngine;

public class UnlockHardEnemyUpgrade : Upgrade
{
    EnemySpawner enemySpawner;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        
        enemySpawner = FindAnyObjectByType<EnemySpawner>();
        if (enemySpawner == null)
        {
                Debug.LogAssertion("Couldn't find any EnemySpawner!");
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        //Upgrade only has 2 levels, 0 = not bought, 1 = bought
        if (item.upgradeLevel == 0) return;
        enemySpawner.AddEnemyToSpawnList(enemySpawner.GetEnemyObjectsList()[1]);
    }
}