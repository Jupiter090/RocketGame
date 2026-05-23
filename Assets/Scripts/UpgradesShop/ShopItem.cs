using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopItem : MonoBehaviour
{
    public ShopItemBlueprint itemBlueprint;
    public int upgradeLevel = 0;

    public bool CanBuyUpgrade()
    {
        return CurrencyManager.instance.GetMoneyAmount() >= itemBlueprint.price[upgradeLevel];
    }

    public void BuyUpgrade()
    {
        CurrencyManager.instance.UseMoney(itemBlueprint.price[upgradeLevel]);
        AudioManager.instance.PlaySound("moneyUsed");
        FindFirstObjectByType<MainMenuUI>().RefreshMoneyIndicators();
        upgradeLevel++;

        UpdateItemDescription();
    }

    public void LoadUpgrade(int level, ShopItemBlueprint blueprint)
    {
        itemBlueprint = blueprint;
        upgradeLevel = level;

        UpdateItemDescription();
    }

    private void UpdateItemDescription()
    {
        //Solution for when the items are loaded in game and not in main menu, because in game there isn't any UI for items
        if(SceneManager.GetActiveScene().buildIndex != 0) return;

        //If the upgrade has reached it's maximum level it's disables the posibility of buying another upgrade level
        bool isMaxLevel = upgradeLevel == itemBlueprint.maxUpgradeLevel;
        itemBlueprint.buyButton.interactable = !isMaxLevel;
        itemBlueprint.priceTxt.gameObject.SetActive(!isMaxLevel);

        itemBlueprint.upgradeLvlTxt.text = isMaxLevel ? "Upgrade level: <b>MAX</b>" : $"Upgrade level: {upgradeLevel}";
        itemBlueprint.priceTxt.text = isMaxLevel ? string.Empty : $"<color=white>Price:</color> {itemBlueprint.price[upgradeLevel]}<sprite=0>";
        string txt = itemBlueprint.useSpecialText ? itemBlueprint.levelText[upgradeLevel] : itemBlueprint.levelAffection[upgradeLevel].ToString();
        itemBlueprint.levelAffectionTxt.text = itemBlueprint.upgradeDescriptionTxt.Replace("[LEVEL]", txt);
    }
}