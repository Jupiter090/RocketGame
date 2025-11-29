using System.Linq;
using UnityEngine;

public class ShopSystem : MonoBehaviour
{
    public ShopItem[] shopItemLists;

    public void Start()
    {
        ShopItem[] items = SaveShop.Load();
        //In case no save file was created befor
        if(items == null)
        {
            SaveShop.Save(shopItemLists);
            return;
        }
        LoadItems(items);
    }

    public void BuyItem(string itemName)
    {

        foreach (ShopItem item in shopItemLists)
        {
            if(item.upgradeName != itemName) continue;

            //Checks if player has enough money if so, it uses that money
            if(CurrencyManager.instance.GetMoneyAmount() < item.price[item.upgradeLevel]) return;
            CurrencyManager.instance.UseMoney(item.price[item.upgradeLevel]);
            FindFirstObjectByType<MainMenuUI>().RefreshMoneyIndicators();

            item.upgradeLevel++;

            //UI
            if(item.upgradeLevel == item.price.Count())
            {
                item.buyButton.interactable = false;
                item.upgradeLvlTxt.text = "Upgrade level: <b>MAX</b>";
                item.priceTxt.gameObject.SetActive(false);
            }
            else
            {
            item.upgradeLvlTxt.text = $"Upgrade level: {item.upgradeLevel}";
            item.priceTxt.text = $"<color=white>Price: </color>{item.price[item.upgradeLevel]}<sprite=0>";
            }
            switch (item.upgradeName)
            {
                case "startingTime":
                    item.levelAffectionTxt.text = $"Addded time: +{item.levelAffection[item.upgradeLevel]}s";
                    break;
                case "speedMultiplier":
                    item.levelAffectionTxt.text = $"Current mutliplier: {item.levelAffection[item.upgradeLevel]}x";
                    break;
                case "moneyMultiplier":
                    item.levelAffectionTxt.text = $"Current multiplier: {item.levelAffection[item.upgradeLevel]}x";
                    break;
                case "moneyPowerUp":
                    item.levelAffectionTxt.text = $"Spawn rate: {item.levelAffection[item.upgradeLevel]}";
                    break;
                default:
                    Debug.Log($"Couldn't find an upgrade with that name! (Name: {itemName})");
                    break;
            }
            SaveShop.Save(shopItemLists);
        }
    }

    public void LoadItems(ShopItem[] itemList)
    {
        //Cycles through every item saved in json and applies it's values to the ones in the UI
        for (int i = 0; i < itemList.Count(); i++)
        {
            if(itemList[i].upgradeLevel == itemList[i].price.Count())
            {
                shopItemLists[i].buyButton.interactable = false;
                shopItemLists[i].upgradeLvlTxt.text = "Upgrade level: <b>MAX</b>";
                shopItemLists[i].priceTxt.gameObject.SetActive(false);
            }
            else
            {
            shopItemLists[i].upgradeLevel = itemList[i].upgradeLevel;
            shopItemLists[i].upgradeLvlTxt.text = $"Upgrade level: {itemList[i].upgradeLevel}";
            shopItemLists[i].priceTxt.text = $"<color=white>Price: </color>{itemList[i].price[itemList[i].upgradeLevel]}<sprite=0>";
            }

            switch (itemList[i].upgradeName)
            {
                case "startingTime":
                    shopItemLists[i].levelAffectionTxt.text = $"Addded time: +{itemList[i].levelAffection[itemList[i].upgradeLevel]}s";
                    break;
                case "speedMultiplier":
                    shopItemLists[i].levelAffectionTxt.text = $"Current multiplier: {itemList[i].levelAffection[itemList[i].upgradeLevel]}x";
                    break;
                case "moneyMultiplier":
                    shopItemLists[i].levelAffectionTxt.text = $"Current multiplier: {itemList[i].levelAffection[itemList[i].upgradeLevel]}x";
                    break;
            }
        }
    }
}
