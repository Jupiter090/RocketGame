using UnityEngine;

public class UpgradeApplier : MonoBehaviour
{

    private ShopItem[] upgrades;

    public void ApplyUpgrades()
    {
        upgrades = FindAnyObjectByType<ShopSystem>().shopItems;
        if(upgrades == null) return;

        /*
        foreach(var item in upgrades)
        {
            switch (item.itemBlueprint.upgradeName)
            {
                case "startingTime":
                    ScriptReferences.instance.timerSystem.AddTime(item.itemBlueprint.levelAffection[item.upgradeLevel]);
                    break;
                case "speedMultiplier":
                    ScriptReferences.instance.touchControl.speedMultiplier = item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;
                case "moneyMultiplier":
                    ScriptReferences.instance.uiManager.moneyMultiplier = item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;
                case "moneyPowerUp":
                    ScriptReferences.instance.pointSpawner.moneyPowerUpAmount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;
                case "pointsSpawnRate":
                    ScriptReferences.instance.pointSpawner.pointsAmount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;
                case "timeUpgrade":
                    PointsCollision.plusTime = item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;
                case "arrowUpgrade":
                    if(item.upgradeLevel == 5)
                    {
                        ScriptReferences.instance.uiManager.arrow.SetActive(true);
                        break;
                    }
                    ScriptReferences.instance.effectGiver.timeArrowUpgradeBought = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;
                case "speedPowerUp":
                    ScriptReferences.instance.pointSpawner.speedPowerUpAmount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;
                case "scoreMultiplierPowerUp":
                    ScriptReferences.instance.pointSpawner.scoreMultiplierPowerUpAmount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;
                case "pointSpawnerPowerUp":
                    ScriptReferences.instance.pointSpawner.pointSpawnerPowerUpAmount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;
                case "timePowerUp":
                    ScriptReferences.instance.pointSpawner.timePowerUpAmount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
                    break;

            }
        }
        */
        ScriptReferences.instance.pointSpawner.SpawnEverything();
    }

}
