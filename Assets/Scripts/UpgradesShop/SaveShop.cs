using System;
using System.IO;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using UnityEngine;

public class SaveShop : MonoBehaviour
{
    public static void Save(ShopItem[] shopItems)
    {
        string path = Application.persistentDataPath + "/shopData.data";

        //Wrapper because need the class to be serializable
        ShopItemList wrapper = new();
        wrapper.SaveData(shopItems);

        string json = JsonUtility.ToJson(wrapper, true);
        //Just prevention from players going into the files and changing the values
        string encryptedJson = Encryption.Encrypt(json);

        File.WriteAllText(path, encryptedJson);
        Debug.Log($"Saved upgrades' data at: {path.Replace("/", @"\")}");
    }

    public static int[] Load()
    {
        string path = Application.persistentDataPath + "/shopData.data";
        if(!File.Exists(path)) return null;
        string json = File.ReadAllText(path);
        string decryptedJson = Encryption.Decrypt(json);
        ShopItemList wrapper = new();
        try
        {
            wrapper = JsonUtility.FromJson<ShopItemList>(decryptedJson);    
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Tried to load shop items but got an error {e}");
            return null;
        }
        Debug.Log($"Loaded upgrades' data from: {path.Replace("/", @"\")}");
        if(wrapper == null) return null;
        return wrapper.upgradeLevels;
    }

    public static void ResetData()
    {
        string path = Application.persistentDataPath + "/shopData.data";

        File.WriteAllText(path, string.Empty);
    }
}

[System.Serializable]
public class ShopItemList
{
    public int[] upgradeLevels;

    public void SaveData(ShopItem[] itemList)
    {
        upgradeLevels = new int[itemList.Length];
        //Saves on which level the upgrade is
        for (int i = 0; i < itemList.Length; i++)
        {
            upgradeLevels[i] = itemList[i].upgradeLevel;
        }
    }
}
