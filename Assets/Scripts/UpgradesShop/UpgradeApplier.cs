using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using Unity.VisualScripting;
using UnityEngine;

public class UpgradeApplier : MonoBehaviour
{

    private ShopItem[] upgrades;

    public void ApplyUpgrades()
    {
        upgrades = FindAnyObjectByType<ShopSystem>().shopItems;
        if(upgrades == null) return;

        upgrades.ForEach(upgrade => upgrade.GetComponent<Upgrade>().ApplyUpgrade());
        
        ScriptReferences.instance.pointSpawner.SpawnAllPointsAndEffects();
    }

}
