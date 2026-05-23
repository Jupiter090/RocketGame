using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SkinShop : MonoBehaviour
{
    public List<SkinItem> skins;

    void Start()
    {
        SkinsWrapper wrapper = SaveSkins.LoadSkinsFromJson();
        if(wrapper == null) LoadSkins();
        else LoadSkins(wrapper.skinItems, wrapper.equippedSkin);
    }

    public void BuySkin(string skinName)
    {
        SkinItem item = skins.Find(skin => skin.skinName == skinName);
        if(item == null)
        {
            Debug.Log($"Couldn't find any skins named {skinName}!");
            return;
        }
        if(CurrencyManager.instance.GetMoneyAmount() <= item.skinPrice)
        {
            AudioManager.instance.PlaySound("denySound");
            return;
        }
        CurrencyManager.instance.UseMoney(item.skinPrice);
        AudioManager.instance.PlaySound("moneyUsed");
        FindFirstObjectByType<MainMenuUI>().RefreshMoneyIndicators();

        //UI
        item.buyButton.gameObject.SetActive(false);
        item.equipButton.gameObject.SetActive(true);
        item.priceTxt.gameObject.SetActive(false);

        //Technical part
        item.isBought = true;

        SaveSkins.SaveSkinsToJson(skins, EquippedSkinInfo.instance.GetEquippedSkin());
        AudioManager.instance.PlaySound("click");
    }

    private void LoadSkins(List<SkinItem> loadedSkins = null, SkinItem equippedSkin = null)
    {
        //In case this is first time loading game
        if(loadedSkins == null)
        {
            //Just so the one equiped by default does appear like so in the menu
            foreach(SkinItem item in skins)
            {
                item.buyButton?.gameObject.SetActive(!item.isBought);
                item.priceTxt?.gameObject.SetActive(!item.isBought);
                item.equipButton?.gameObject.SetActive(item.isBought);
                if(item.equipButton != null) item.equipButton.interactable = !item.isEquiped;
                equippedSkin = item.isEquiped ? item : equippedSkin;
            }
            EquippedSkinInfo.instance.SetEquippedSkin(equippedSkin);
            return;
        }

        //Sets all the data from the saved data to the items in skin shop
        for (int i = 0; i < loadedSkins.Count; i++)
        {
            skins[i].buyButton?.gameObject.SetActive(!loadedSkins[i].isBought);
            skins[i].priceTxt?.gameObject.SetActive(!loadedSkins[i].isBought);
            skins[i].equipButton?.gameObject.SetActive(loadedSkins[i].isBought);
            if(skins[i].equipButton != null) skins[i].equipButton.interactable = !loadedSkins[i].isEquiped;
            skins[i].isBought = loadedSkins[i].isBought;
            skins[i].isEquiped = loadedSkins[i].isEquiped;
            if(skins[i].isEquiped) equippedSkin = skins[i];
        }
        EquippedSkinInfo.instance.SetEquippedSkin(equippedSkin);
    }

    public void EquipSkin(string skinName)
    {
        SkinItem oldSkin = EquippedSkinInfo.instance.GetEquippedSkin();
        SkinItem newSkin = skins.Find(skin => skin.skinName == skinName);
        if(newSkin == null)
        {
            Debug.Log($"Wasn't able to equip a skin named {newSkin.skinName}, because it wasn't found!");
            return;
        }

        EquippedSkinInfo.instance.SetEquippedSkin(newSkin);
        oldSkin.isEquiped = false;
        oldSkin.equipButton.interactable = true;
        newSkin.isEquiped = true;
        newSkin.equipButton.interactable = false;

        SaveSkins.SaveSkinsToJson(skins, newSkin);
        AudioManager.instance.PlaySound("click");
    }
}
