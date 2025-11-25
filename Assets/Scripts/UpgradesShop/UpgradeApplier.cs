using UnityEngine;

public class UpgradeApplier : MonoBehaviour
{

    private ShopItem[] upgrades;

    void Start()
    {
        upgrades = SaveShop.Load();
        if(upgrades == null) return;

        foreach(ShopItem item in upgrades)
        {
            switch (item.upgradeName)
            {
                case "startingTime":
                    ScriptReferences.instance.timerSystem.AddTime(item.levelAffection[item.upgradeLevel]);
                    break;
            }
        }
    }

}
