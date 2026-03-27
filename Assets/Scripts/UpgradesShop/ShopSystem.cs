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

    public void Start()
    {
        if(SceneManager.GetActiveScene().buildIndex != 0) return;
        LoadArrays();
    }

    public void LoadArrays()
    {
        int[] itemsLevels = SaveShop.Load();
        shopItems = new ShopItem[shopItemsBlueprints.Length];
        //In case no save file was created before
        if(itemsLevels == null)
        {
            int i = 0;
            foreach(var item in shopItemsBlueprints)
            {
                GameObject itemGO = new GameObject("shopItem");
                itemGO.transform.SetParent(shopItemParent.transform);
                shopItems[i] = itemGO.AddComponent(typeof(ShopItem)) as ShopItem;
                itemGO.AddComponent(item.upgrade.GetType());
                shopItems[i].itemBlueprint = item;
                i++;
            }
            return;
        }
        LoadItems(itemsLevels);
    }

    public void BuyItem(string itemName)
    {
        var item = Array.Find(shopItems, i => i.itemBlueprint.upgradeName == itemName);
        if(item == null)
        { 
            Debug.Log($"Couldn't find any upgrades named {itemName}!");
            return;
        }
        if(!item.CanBuyUpgrade()) return;
        item.BuyUpgrade();
        SaveShop.Save(shopItems);
        AudioManager.instance.PlaySound("click");

        
    }

    public void LoadItems(int[] itemLevels)
    {
        int i = 0;
        foreach(var level in itemLevels)
        {
            GameObject itemGO = new GameObject("shopItem");
            itemGO.transform.SetParent(shopItemParent.transform);
            shopItems[i] = itemGO.AddComponent(typeof(ShopItem)) as ShopItem;
            itemGO.AddComponent(shopItemsBlueprints[i].upgrade.GetType());
            shopItems[i].LoadUpgrade(level, shopItemsBlueprints[i]);
            i++;
        }
        if(itemLevels.Length == shopItemsBlueprints.Length) return;
        //Executes only if there were more upgrades added with an update
        for (int j = i; j < shopItemsBlueprints.Length; j++)
        {
            GameObject itemGO = new GameObject("shopItem");
            itemGO.transform.SetParent(shopItemParent.transform);
            shopItems[j] = itemGO.AddComponent(typeof(ShopItem)) as ShopItem;
            itemGO.AddComponent(shopItemsBlueprints[j].upgrade.GetType());
            shopItems[j].itemBlueprint = shopItemsBlueprints[j];
        }
    }
}
