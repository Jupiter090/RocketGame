using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Achievements
{
    public class AchievementSaveSystem
    {
        const string FILE_NAME = "achievements";
        
        public static void SaveAchievements(int[] achievementLevels, List<Achievement> achievements)
        {
            SaveData data = new SaveData(achievements)
            {
                levels = achievementLevels
            };
            
            string json = JsonUtility.ToJson(data);
            string encryptedJson = Encryption.Encrypt(json);

            string path = Application.persistentDataPath + $"/{FILE_NAME}.data";

            File.WriteAllText(path, encryptedJson);
            Debug.Log($"Saved achievements at {path.Replace("/", @"\")}");
        }

        public static SaveData LoadAchievements()
        {
            string path = Application.persistentDataPath + $"/{FILE_NAME}.data";

            if(!File.Exists(path)) return null;
            
            string encryptedJson = File.ReadAllText(path);
            string json = Encryption.Decrypt(encryptedJson);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            Debug.Log($"Loaded achievements from {path.Replace("/", @"\")}");

            return data;
        }
    }
}

public class SaveData
{
    public int[] levels;
    public bool[] unlockStatus;
    public bool[] claimedStatus;

    public SaveData(List<Achievement> achievements)
    {
        unlockStatus = new bool[achievements.Count];
        claimedStatus = new bool[achievements.Count];

        for (int i = 0; i < achievements.Count; i++)
        {
            unlockStatus[i] = achievements[i].Unlocked;
            claimedStatus[i] = achievements[i].Claimed;
        }
    }
}