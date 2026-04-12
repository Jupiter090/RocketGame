using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ShopItemBlueprint
{
    [Header("Name")]
    public string upgradeName;

    [Header("Upgrade levels")]
    [Tooltip("The amount of items in these list sets the amount of upgrades this item has")]
    public float[] price;
    public float[] levelAffection;
    public bool useSpecialText;
    public string[] levelText;
    public int maxUpgradeLevel;

    [Space]
    [Header("Item description")]
    [Tooltip("Put '[LEVEL]' where you want the upgrade's level to be displayed")]
    public string upgradeDescriptionTxt;

    [Space]
    [Header("UI")]
    public TMP_Text priceTxt;
    public TMP_Text levelAffectionTxt;
    public TMP_Text upgradeLvlTxt;
    public Button buyButton;

    public Upgrade upgrade;
   
}
