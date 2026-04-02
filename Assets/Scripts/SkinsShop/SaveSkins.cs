using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveSkins : MonoBehaviour
{
    public static void SaveSkinsToJson(List<SkinItem> skins, SkinItem equippedSkin)
    {
        string path = Application.persistentDataPath + "/skinsData.data";
        SkinsWrapper wrapper = new()
        {
            skinItems = skins,
            equippedSkin = equippedSkin
        };

        string json = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(path, json);

        Debug.Log($"Saved shop data at: {path.Replace("/", @"\")}");
    }

    public static SkinsWrapper LoadSkinsFromJson()
    {
        string path = Application.persistentDataPath + "/skinsData.data";

        if(!File.Exists(path)) return null;

        string json = File.ReadAllText(path);

        SkinsWrapper wrapper = JsonUtility.FromJson<SkinsWrapper>(json);
        if(wrapper == null) return null;

        Debug.Log($"Loaded skin's data from: {path.Replace("/", @"\")}");  
        return wrapper;
    }
}


[System.Serializable]
public class SkinsWrapper
{
    public List<SkinItem> skinItems;

    public SkinItem equippedSkin;
}
