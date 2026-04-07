using UnityEngine;

public class MoneyPowerUpUpgrade : Upgrade
{
    PowerUpsSpawner spawner;

    void Awake()
    {
        spawner = FindAnyObjectByType<PowerUpsSpawner>();

        if(spawner == null)
        {
            Debug.LogAssertion("Couldn't find any PowerUpsSpawner!");
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = spawner.powerUps.Find(powerUp => powerUp is MoneyPowerUp);
        power.SetAmountToSpawn((int)item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}