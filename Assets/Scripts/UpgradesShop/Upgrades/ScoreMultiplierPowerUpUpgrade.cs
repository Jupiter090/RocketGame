using UnityEngine;

public class ScoreMultiplierPowerUpUpgrade : Upgrade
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
        power = spawner.powerUps.Find(powerUp => powerUp is ScoreMultiplierPowerUp);
        power.SetAmountToSpawn((int)item.itemBlueprint.levelAffection[item.upgradeLevel]);
        FindAnyObjectByType<ScoreMultiplierManager>(findObjectsInactive: UnityEngine.FindObjectsInactive.Include).SetTime(15f);
    }
}