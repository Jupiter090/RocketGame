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
                    ScriptReferences.instance.pointSpawner.SpawnEverything();
                    break;
            }
        }
    }

}
