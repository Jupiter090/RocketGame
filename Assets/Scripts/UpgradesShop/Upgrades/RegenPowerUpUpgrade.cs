using System;
using UnityEngine;

public class RegenPowerUpUpgrade : Upgrade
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
        power = spawner.powerUps.Find(powerUp => powerUp is RegenPowerUp);
        power.SetAmountToSpawn((int)item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}