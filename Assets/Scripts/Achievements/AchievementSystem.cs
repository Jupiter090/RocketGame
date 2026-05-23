
using Achievements;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AchievementSystem : MonoBehaviour
{
    [SerializeField] StatType typeToShow;
    
    [SerializeField] List<Achievement> achievements;
    [SerializeField] AchievementUI achievementUI;
    [SerializeField] AchievementToastUI achievementToastUI;
    int[] levelOfAchievementGained;

    void Awake()
    {
        SaveData data = AchievementSaveSystem.LoadAchievements();
        if (data == null)
        {
            //Creates an array list with the amount of items in the achievement type enum
            levelOfAchievementGained = new int[Enum.GetValues(typeof(StatType)).Length];
            achievementUI.LoadAchievementsUI();
            return;
        }
        levelOfAchievementGained = data.levels;
        for (int i = 0; i < achievements.Count; i++)
        {
            achievements[i].Unlocked = data.unlockStatus[i];
            achievements[i].Claimed = data.claimedStatus[i];
        }
        
        achievementUI.LoadAchievementsUI();
    }

    public void CheckForAchievementUnlock(StatType type, int value)
    {
        StartCoroutine(CanUnlockAchievement(type, value));
    }

    IEnumerator CanUnlockAchievement(StatType type, int value)
    {
        //Find all the achievements of the type provided
        List<Achievement> achievementsOfType = achievements.FindAll(achievement => achievement.GetAchievementType() == type);
        int levelOfAchievement = levelOfAchievementGained[(int)type];
        int requirement = achievementsOfType[levelOfAchievement].GetRequirement();

        //Checks if the requirement is met 
        while (requirement <= value)
        {
            if (levelOfAchievement >= achievementsOfType.Count - 1) yield break;
            
            UnlockAchievement(achievementsOfType[levelOfAchievement]);

            //When the achievement reached it's level
            if (achievementsOfType.Count - 1 == levelOfAchievement) break;
            //Moves the achievement and requirement up a level
            levelOfAchievement++;
            requirement = achievementsOfType[levelOfAchievement].GetRequirement();
        }
        yield break;
    }

    void UnlockAchievement(Achievement achievement)
    {
        achievement.Unlocked = true;
        Debug.Log($"Unlocked achievement of name {achievement.GetName()}!");
        
        levelOfAchievementGained[(int)achievement.GetAchievementType()]++;
        achievementToastUI.AddAchievementToShow(achievement);
        AchievementSaveSystem.SaveAchievements(levelOfAchievementGained, achievements);
    }

    public List<Achievement> GetAchievements()
    {
        return achievements;
    }

    public int[] GetAchievementLevelsGained()
    {
        return levelOfAchievementGained;
    }
    
}
