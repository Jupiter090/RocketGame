using System.Linq;
using UnityEngine;

public class ShopSystem : MonoBehaviour
{
    public ShopItemBlueprint[] shopItemsBlueprints;
    public ShopItem[] shopItems;

    public GameObject shopItemParent;

    public void Start()
    {
        if (shopItems != null) return;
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
                shopItems[i].itemBlueprint = shopItemsBlueprints[i];
                i++;
            }
            return;
        }
        LoadItems(itemsLevels);
    }

    public void BuyItem(string itemName)
    {

        foreach(var item in shopItems)
        {
            if(item.itemBlueprint.upgradeName != itemName) continue;
            if(!item.CanBuyUpgrade()) return;

            item.BuyUpgrade();

            SaveShop.Save(shopItems);
            AudioManager.instance.PlaySound("click");
            return;  
        }

        Debug.Log($"Couldn't find any upgrades named {itemName}!");
    }

    public void LoadItems(int[] itemLevels)
    {
        int i = 0;
        foreach(var level in itemLevels)
        {
            GameObject itemGO = new GameObject("shopItem");
            itemGO.transform.SetParent(shopItemParent.transform);
            shopItems[i] = itemGO.AddComponent(typeof(ShopItem)) as ShopItem;
            shopItems[i].LoadUpgrade(level, shopItemsBlueprints[i]);
            i++;
        }
    }
}
