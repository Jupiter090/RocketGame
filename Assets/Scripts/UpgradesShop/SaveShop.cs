using System;
using System.IO;
using UnityEngine;

public class SaveShop : MonoBehaviour
{
    public static void Save(ShopItem[] shopItems)
    {
        string path = Application.persistentDataPath + "/shopData.json";

        //Wrapper because need the class to be serializable
        ShopItemList wrapper = new ShopItemList();
        wrapper.shopItemsList = shopItems;

        string json = JsonUtility.ToJson(wrapper, true);

        File.WriteAllText(path, json);
        Debug.Log($"Saved shop data at: {path.Replace("/", @"\")}");
    }

    public static ShopItem[] Load()
    {
        string path = Application.persistentDataPath + "/shopData.json";
        string json = File.ReadAllText(path);

        ShopItemList wrapper = new ShopItemList();
        wrapper = JsonUtility.FromJson<ShopItemList>(json);
        if(wrapper == null) return null;
        return wrapper.shopItemsList;
    }

    public static void ResetData()
    {
        string path = Application.persistentDataPath + "/shopData.json";
        string json = String.Empty;

        File.WriteAllText(path, json);
    }
}

[System.Serializable]
public class ShopItemList
{
    public ShopItem[] shopItemsList;
}
