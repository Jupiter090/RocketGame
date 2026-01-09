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
                case "pointsSpawnRate":
                    item.levelAffectionTxt.text = $"Spawn rate: {item.levelAffection[item.upgradeLevel]}";
                    break;
                case "timeUpgrade":
                    item.levelAffectionTxt.text = $"When point is picked up: +{item.levelAffection[item.upgradeLevel]}s";
                    break;
                case "arrowUpgrade":
                    item.levelAffectionTxt.text = $"Time arrow is shown for: {item.levelAffection[item.upgradeLevel]}s";
                    //If it's max level the arrow is alway shown
                    if (item.upgradeLevel == 5)
                    {
                        item.levelAffectionTxt.text = $"Time arrow is shown for: Infinite";
                    }
                    break;
                case "speedPowerUp":
                    item.levelAffectionTxt.text = $"Spawn rate: {item.levelAffection[item.upgradeLevel]}";
                    break;
                case "scoreMultiplierPowerUp":
                    item.levelAffectionTxt.text = $"Spawn rate: {item.levelAffection[item.upgradeLevel]}";
                    break;
                case "pointSpawnerPowerUp":
                    item.levelAffectionTxt.text = $"Spawn rate: {item.levelAffection[item.upgradeLevel]}";
                    break;
                case "timePowerUp":
                    item.levelAffectionTxt.text = $"Spawn rate: {item.levelAffection[item.upgradeLevel]}";
                    break;
            }
            SaveShop.Save(shopItemLists);
            AudioManager.instance.PlaySound("click");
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
                shopItemLists[i].upgradeLevel = itemList[i].upgradeLevel;
            }
            else
            {
            shopItemLists[i].upgradeLevel = itemList[i].upgradeLevel;
            shopItemLists[i].upgradeLvlTxt.text = $"Upgrade level: {itemList[i].upgradeLevel}";
            shopItemLists[i].priceTxt.text = $"<color=white>Price: </color>{shopItemLists[i].price[itemList[i].upgradeLevel]}<sprite=0>";
            }

            //UI for special text for each one of the upgrades
            switch (itemList[i].upgradeName)
            {
                case "startingTime":
                    shopItemLists[i].levelAffectionTxt.text = $"Addded time: +{shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}s";
                    break;
                case "speedMultiplier":
                    shopItemLists[i].levelAffectionTxt.text = $"Current multiplier: {shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}x";
                    break;
                case "moneyMultiplier":
                    shopItemLists[i].levelAffectionTxt.text = $"Current multiplier: {shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}x";
                    break;
                case "moneyPowerUp":
                    shopItemLists[i].levelAffectionTxt.text = $"Spawn rate: {shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}";
                    break;
                case "pointsSpawnRate":
                    shopItemLists[i].levelAffectionTxt.text = $"Spawn rate: {shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}";
                    break;
                case "timeUpgrade":
                    shopItemLists[i].levelAffectionTxt.text = $"When point is picked up: +{shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}s";
                    break;
                case "arrowUpgrade":
                    shopItemLists[i].levelAffectionTxt.text = $"Time arrow is shown for: {shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}s";
                    //If it's max level the arrow is alway shown
                    if (itemList[i].upgradeLevel == 5)
                    {
                        shopItemLists[i].levelAffectionTxt.text = $"Time arrow is shown for: Infinite";
                    }
                    break;
                case "speedPowerUp":
                    shopItemLists[i].levelAffectionTxt.text = $"Spawn rate: {shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}";
                    break;
                case "scoreMultiplierPowerUp":
                    shopItemLists[i].levelAffectionTxt.text = $"Spawn rate: {shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}";
                    break;
                case "pointSpawnerPowerUp":
                    shopItemLists[i].levelAffectionTxt.text = $"Spawn rate: {shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}";
                    break;
                case "timePowerUp":
                    shopItemLists[i].levelAffectionTxt.text = $"Spawn rate: {shopItemLists[i].levelAffection[itemList[i].upgradeLevel]}";
                    break;
            }
        }
    }
}
