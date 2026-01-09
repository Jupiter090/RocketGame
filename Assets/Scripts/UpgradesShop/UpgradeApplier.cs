using UnityEngine;

public class UpgradeApplier : MonoBehaviour
{

    private ShopItem[] upgrades;

    public void ApplyUpgrades()
    {
        upgrades = SaveShop.Load();
        if(upgrades == null) return;

        foreach(var item in upgrades)
        {
            switch (item.upgradeName)
            {
                case "startingTime":
                    ScriptReferences.instance.timerSystem.AddTime(item.levelAffection[item.upgradeLevel]);
                    break;
                case "speedMultiplier":
                    ScriptReferences.instance.touchControl.speedMultiplier = item.levelAffection[item.upgradeLevel];
                    break;
                case "moneyMultiplier":
                    ScriptReferences.instance.timerSystem.moneyMultiplier = item.levelAffection[item.upgradeLevel];
                    break;
                case "moneyPowerUp":
                    ScriptReferences.instance.pointSpawner.moneyPowerUpAmount = (int)item.levelAffection[item.upgradeLevel];
                    break;
                case "pointsSpawnRate":
                    ScriptReferences.instance.pointSpawner.pointsAmount = (int)item.levelAffection[item.upgradeLevel];
                    break;
                case "timeUpgrade":
                    PointsCollision.plusTime = item.levelAffection[item.upgradeLevel];
                    break;
                case "arrowUpgrade":
                    if(item.upgradeLevel == 5)
                    {
                        ScriptReferences.instance.uiManager.arrow.SetActive(true);
                        return;
                    }
                    ScriptReferences.instance.effectGiver.timeArrowUpgradeBought = (int)item.levelAffection[item.upgradeLevel];
                    break;
                case "speedPowerUp":
                    ScriptReferences.instance.pointSpawner.speedPowerUpAmount = (int)item.levelAffection[item.upgradeLevel];
                    break;
                case "scoreMultiplierPowerUp":
                    ScriptReferences.instance.pointSpawner.scoreMultiplierPowerUpAmount = (int)item.levelAffection[item.upgradeLevel];
                    break;
                case "pointSpawnerPowerUp":
                    ScriptReferences.instance.pointSpawner.pointSpawnerPowerUpAmount = (int)item.levelAffection[item.upgradeLevel];
                    break;
                case "timePowerUp":
                    ScriptReferences.instance.pointSpawner.timePowerUpAmount = (int)item.levelAffection[item.upgradeLevel];
                    break;

            }
        }
        ScriptReferences.instance.pointSpawner.SpawnEverything();
    }

}
