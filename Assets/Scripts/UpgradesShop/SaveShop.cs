using System;
using System.IO;
using UnityEngine;

public class SaveShop : MonoBehaviour
{
    public static void Save(ShopItem[] shopItems)
    {
        string path = Application.persistentDataPath + "/shopData.data";

        //Wrapper because need the class to be serializable
        ShopItemList wrapper = new ShopItemList
        {
            shopItemsList = shopItems
        };
        wrapper.SaveData();

        string json = JsonUtility.ToJson(wrapper, true);
        string encryptedJson = Encryption.Encrypt(json);

        File.WriteAllText(path, encryptedJson);
        Debug.Log($"Saved shop data at: {path.Replace("/", @"\")}");
    }

    public static int[] Load()
    {
        string path = Application.persistentDataPath + "/shopData.data";
        if(!File.Exists(path)) return null;
        string json = File.ReadAllText(path);
        string decryptedJson = Encryption.Decrypt(json);
        ShopItemList wrapper = new ShopItemList();
        try
        {
            
            wrapper = JsonUtility.FromJson<ShopItemList>(decryptedJson);    
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Tried to load shop items but got an error {e}");
            return null;
        }
        if(wrapper == null) return null;
        return wrapper.upgradeLevels;
    }

    public static void ResetData()
    {
        string path = Application.persistentDataPath + "/shopData.data";
        string json = String.Empty;

        File.WriteAllText(path, json);
    }
}

[System.Serializable]
public class ShopItemList
{

    public ShopItem[] shopItemsList; 
    public int[] upgradeLevels;

    public void SaveData()
    {
        upgradeLevels = new int[shopItemsList.Length];
        int i = 0;
        foreach (var item in shopItemsList)
        {
            upgradeLevels[i] = item.upgradeLevel;
            i++;
        }
    }
}
