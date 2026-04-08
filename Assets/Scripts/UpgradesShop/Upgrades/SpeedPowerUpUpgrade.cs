using UnityEngine;

public class SpeedPowerUpUpgrade : Upgrade
{
    PowerUpsSpawner spawner;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        spawner = FindAnyObjectByType<PowerUpsSpawner>();

        if(spawner == null)
        {
            Debug.LogAssertion("Couldn't find any PowerUpsSpawner!");
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = spawner.powerUps.Find(powerUp => powerUp is SpeedPowerUp);
        power.SetAmountToSpawn((int)item.itemBlueprint.levelAffection[item.upgradeLevel]);
        FindAnyObjectByType<SpeedPowerUpManager>(findObjectsInactive: UnityEngine.FindObjectsInactive.Include).SetTime(5f);
    }
}