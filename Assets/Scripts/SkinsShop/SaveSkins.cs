using System.IO;
using UnityEngine;

public class SaveSkins : MonoBehaviour
{
    public static void SaveSkinsToJson(SkinItem[] skins, string equipedSkin)
    {
        string path = Application.persistentDataPath + "/skinsData.data";
        SkinsWrapper wrapper = new SkinsWrapper();
        wrapper.skinItems = skins;
        wrapper.equipedSkin = equipedSkin;

        string json = JsonUtility.ToJson(wrapper, true);
        string encryptedJson = Encryption.Encrypt(json);
        File.WriteAllText(path, encryptedJson);

        Debug.Log($"Saved shop data at: {path.Replace("/", @"\")}");
    }

    public static SkinsWrapper LoadSkinsFromJson()
    {
        string path = Application.persistentDataPath + "/skinsData.data";

        if(!File.Exists(path)) return null;

        string json = File.ReadAllText(path);
        string decryptedJson = Encryption.Decrypt(json);

        SkinsWrapper wrapper = JsonUtility.FromJson<SkinsWrapper>(decryptedJson);
        if(wrapper == null) return null;

        Debug.Log($"Loaded data from: {path.Replace("/", @"\")}");  
        return wrapper;
    }
}


[System.Serializable]
public class SkinsWrapper
{
    public SkinItem[] skinItems;

    public string equipedSkin;
}
