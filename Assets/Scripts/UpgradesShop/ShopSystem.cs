using System;
using System.Linq;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopSystem : MonoBehaviour
{
    public ShopItemBlueprint[] shopItemsBlueprints;
    public ShopItem[] shopItems;

    public GameObject shopItemParent;

    [SerializeField] UpgradeApplier upgradeApplier;

    public void Start()
    {
        LoadArrays();
    }

    public void LoadArrays()
    {
        int[] itemsLevels = SaveShop.Load();
        shopItems = new ShopItem[shopItemsBlueprints.Length];
        //In case no save file was created before
        if(itemsLevels == null)
        {
            for (int i = 0; i < shopItemsBlueprints.Length; i++)
            {
                GameObject itemGO = new GameObject("shopItem");
                itemGO.transform.SetParent(shopItemParent.transform);
                shopItems[i] = itemGO.AddComponent(typeof(ShopItem)) as ShopItem;
                itemGO.AddComponent(shopItemsBlueprints[i].upgrade.GetType());
                shopItems[i].itemBlueprint = shopItemsBlueprints[i];
            }
            SaveShop.Save(shopItems);
            return;
        }
        LoadItems(itemsLevels);

        if(SceneManager.GetActiveScene().buildIndex == 0) return;
        upgradeApplier.ApplyUpgrades();
    }

    public void BuyItem(string itemName)
    {
        var item = Array.Find(shopItems, i => i.itemBlueprint.upgradeName == itemName);
        if(item == null)
        { 
            Debug.Log($"Couldn't find any upgrades named {itemName}!");
            return;
        }
        if(!item.CanBuyUpgrade())
        {
            AudioManager.instance.PlaySound("denySound");
            return;
        }
        item.BuyUpgrade();
        SaveShop.Save(shopItems);
        AudioManager.instance.PlaySound("click");

        
    }

    void LoadItems(int[] itemLevels)
    {
        for (int i = 0; i < itemLevels.Length; i++)
        {
            GameObject itemGO = new("shopItem");
            itemGO.transform.SetParent(shopItemParent.transform);
            shopItems[i] = itemGO.AddComponent(typeof(ShopItem)) as ShopItem;
            itemGO.AddComponent(shopItemsBlueprints[i].upgrade.GetType());
            shopItems[i].LoadUpgrade(itemLevels[i], shopItemsBlueprints[i]);
        }
        if(itemLevels.Length == shopItemsBlueprints.Length) return;
        //Executes only if there were more upgrades added with an update
        for (int j = itemLevels.Length-1; j < shopItemsBlueprints.Length; j++)
        {
            GameObject itemGO = new("shopItem");
            itemGO.transform.SetParent(shopItemParent.transform);
            shopItems[j] = itemGO.AddComponent(typeof(ShopItem)) as ShopItem;
            itemGO.AddComponent(shopItemsBlueprints[j].upgrade.GetType());
            shopItems[j].itemBlueprint = shopItemsBlueprints[j];
        }
    }
}
