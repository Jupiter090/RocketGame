using UnityEngine;

public class RegenUpgrade : Upgrade
{
    RegenPowerUp regen;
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
        regen = spawner.powerUps.Find(powerUp => powerUp is RegenPowerUp) as RegenPowerUp;
        regen.healthToRegenerate = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}