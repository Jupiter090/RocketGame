using UnityEngine;

public class SkinShop : MonoBehaviour
{
    public SkinItem[] skins;

    void Start()
    {
        SkinsWrapper wrapper = SaveSkins.LoadSkinsFromJson();
        if(wrapper == null) LoadSkins(null, null);
        else LoadSkins(wrapper.skinItems, wrapper.equipedSkin);
    }

    public void BuySkin(string skinName)
    {
        foreach (SkinItem item in skins)
        {
            if(item.skinName != skinName) continue;

            //Money part
            if(CurrencyManager.instance.GetMoneyAmount() <= item.skinPrice) return;
            CurrencyManager.instance.UseMoney(item.skinPrice);
            FindFirstObjectByType<MainMenuUI>().RefreshMoneyIndicators();

            //UI
            item.buyButton.gameObject.SetActive(false);
            item.equipButton.gameObject.SetActive(true);
            item.priceTxt.gameObject.SetActive(false);

            //Technical part
            item.isBought = true;

            SaveSkins.SaveSkinsToJson(skins, ScriptReferences.instance.equipedSkin);
        }
        AudioManager.instance.PlaySound("click");
    }

    private void LoadSkins(SkinItem[] loadedSkins, string equipedSkin)
    {
        //In case this is first time loading game
        if(loadedSkins == null)
        {
            //Just so the one defualtly equiped is shown so in the menu
            foreach(SkinItem item in skins)
            {
                item.buyButton.gameObject.SetActive(!item.isBought);
                item.equipButton.gameObject.SetActive(item.isBought);
                item.equipButton.interactable = !item.isEquiped;
                item.priceTxt.gameObject.SetActive(!item.isBought);
            }
            return;
        }

        //Equips previously equiped skin
        ScriptReferences.instance.equipedSkin = equipedSkin;

        //Sets all the data from the saved data to the items in skin shop
        for (int i = 0; i < loadedSkins.Length; i++)
        {
            skins[i].buyButton.gameObject.SetActive(!loadedSkins[i].isBought);
            skins[i].priceTxt.gameObject.SetActive(!loadedSkins[i].isBought);
            skins[i].equipButton.gameObject.SetActive(loadedSkins[i].isBought);
            skins[i].isBought = loadedSkins[i].isBought;
            skins[i].isEquiped = loadedSkins[i].isEquiped;

            if(skins[i].skinName == equipedSkin)
            {
                skins[i].equipButton.interactable = false;
            }
        }
    }

    public void EquipSkin(string skinName)
    {
        string oldSkin = ScriptReferences.instance.equipedSkin;
        ScriptReferences.instance.equipedSkin = skinName;

        foreach(SkinItem item in skins)
        {
            if(item.skinName == oldSkin)
            {
                item.equipButton.interactable = true;
            }
            if(item.skinName == skinName)
            {
                item.equipButton.interactable = false;
            }
        }
        SaveSkins.SaveSkinsToJson(skins, skinName);
        AudioManager.instance.PlaySound("click");
    }
}
