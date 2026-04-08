using UnityEngine;

public class ArrowUpgrade : Upgrade
{
    PointingArrowUI pointingArrowUI;
    PowerUpsSpawner spawner;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        pointingArrowUI = FindAnyObjectByType<PointingArrowUI>();

        if(pointingArrowUI == null)
        {
            Debug.LogAssertion("There wasn't any pointingArrowUI found!");
        }
        spawner = FindAnyObjectByType<PowerUpsSpawner>();

        if(spawner == null)
        {
            Debug.LogAssertion("Couldn't find any PowerUpsSpawner!");
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = spawner.powerUps.Find(powerUp => powerUp is ArrowPowerUp);
        if(item.upgradeLevel == 5)
        {
            pointingArrowUI.ActivateArrow();
            power.SetAmountToSpawn(0);
            return;
        }
        power.SetAmountToSpawn(item.upgradeLevel == 0 ? 0 : 5);
        FindAnyObjectByType<ArrowPowerUpManager>(findObjectsInactive: UnityEngine.FindObjectsInactive.Include).SetTime(item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}