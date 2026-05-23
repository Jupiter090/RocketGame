using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AchievementUI : MonoBehaviour
{
    List<Achievement> achievements;
    int[] achievementLevels;
    
    [SerializeField] GameObject achievementUIPrefab;
    [SerializeField] GameObject unlockedAchievementsPanel;
    [SerializeField] GameObject toBeUnlockedAchievementsPanel;
    RectTransform unlockedAchievementsTransform;
    RectTransform toBeUnlockedAchievementsTransform;
    
    [SerializeField] AchievementSystem achievementSystem;
    [SerializeField] MessageUI messageUI;

    const int HEIGHT_OF_ACHIEVEMENT_UI_ELEMENT = 130;

    Dictionary<StatType, string> achievementTypeToObjectiveTxt = new Dictionary<StatType, string>
    {
        {StatType.Score, "Gain [VALUE] score"},
        {StatType.CurrencyGained, "Earn [VALUE]<sprite=0>"},
        {StatType.TimeSurvivedFor, "Survive for [VALUE]s"},
        {StatType.EnemiesKilled, "Kill [VALUE] enemies"}
    };
    
    public void LoadAchievementsUI()
    {
        //Only for the main menu UI
        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("MainMenu")) return;
        achievements = achievementSystem.GetAchievements();
        achievementLevels = achievementSystem.GetAchievementLevelsGained();
        unlockedAchievementsTransform = unlockedAchievementsPanel.GetComponent<RectTransform>();
        toBeUnlockedAchievementsTransform = toBeUnlockedAchievementsPanel.GetComponent<RectTransform>();
        
        LoadAchievementIntoUI();
    }

    void LoadAchievementIntoUI()
    {
        float heightOfUnlockedPanel = 0f;
        float heightOfToBeUnlockedPanel = 0f;
        float yPosOfUnlockedAchievement = 0f;
        
        for (int i = 0; i < Enum.GetValues(typeof(StatType)).Length; i++)
        {
            int levelGained = achievementLevels[i];
            List<Achievement> achievementsOfType = achievements.FindAll(achievement => achievement.GetAchievementType() == (StatType)i);

            //This is for the already unlocked achievements
            for (int j = 0; j < levelGained; j++)
            {
                CreateAchievementUIElement(
                    unlockedAchievementsPanel.transform, 
                    yPosOfUnlockedAchievement, 
                    achievementsOfType[j].GetName(),
                    achievementTypeToObjectiveTxt[(StatType)i].Replace("[VALUE]", achievementsOfType[j].GetRequirement().ToString()),
                    achievementsOfType[j].GetRequirement(),
                    achievementsOfType[j].GetRequirement(),
                    achievementsOfType[j].Unlocked && !achievementsOfType[j].Claimed,
                    $"CLAIM\n+{achievementsOfType[j].GetReward()}<sprite=0>",
                    achievementsOfType[j].GetReward(),
                    achievementsOfType[j]);
                heightOfUnlockedPanel += HEIGHT_OF_ACHIEVEMENT_UI_ELEMENT;
                yPosOfUnlockedAchievement -= HEIGHT_OF_ACHIEVEMENT_UI_ELEMENT;
            }
            
            //Yet to be unlocked achievements
            Achievement achievement = achievementsOfType[levelGained];
            CreateAchievementUIElement(
                toBeUnlockedAchievementsPanel.transform,
                -(HEIGHT_OF_ACHIEVEMENT_UI_ELEMENT * i),
                achievement.GetName(),
                achievementTypeToObjectiveTxt[(StatType)i].Replace("[VALUE]", achievement.GetRequirement().ToString()),
                Mathf.Round(PlayerPrefs.GetFloat(((StatType)i).ToString())), 
                achievement.GetRequirement(),
                achievement.Unlocked && !achievement.Claimed);
            heightOfToBeUnlockedPanel += HEIGHT_OF_ACHIEVEMENT_UI_ELEMENT;
        }
        unlockedAchievementsTransform.sizeDelta = new Vector2(unlockedAchievementsTransform.sizeDelta.x, heightOfUnlockedPanel);
        toBeUnlockedAchievementsTransform.sizeDelta = new Vector2(toBeUnlockedAchievementsTransform.sizeDelta.x, heightOfToBeUnlockedPanel);
    }

    void CreateAchievementUIElement(Transform parent, float yPos, string achievementName, string objectiveTxt, float progress, float maxValue, bool showClaimBtn, string claimBtnTxt = "", int reward = 0, Achievement achievement = null)
    {
        GameObject achievementGo = Instantiate(achievementUIPrefab);
        achievementGo.transform.SetParent(parent);
        RectTransform rectTransform = achievementGo.GetComponent<RectTransform>();
        AchievementUIElement uiElement = achievementGo.GetComponent<AchievementUIElement>();
        ClaimBtn claimBtn = uiElement.achievementClaimBtn.GetComponent<ClaimBtn>();

        rectTransform.anchoredPosition = new Vector2(0, yPos);
        uiElement.achievementNameTxt.text = achievementName;
        uiElement.achievementObjectiveTxt.text = $"Objective: {objectiveTxt}";
        string progressTxt = progress / maxValue == 1 ? "<sprite=1>" : $"{progress}/{maxValue}";
        uiElement.achievementProgressTxt.text = $"Progress: {progressTxt}";
        uiElement.achievementClaimBtn.gameObject.SetActive(showClaimBtn);

        if (!showClaimBtn) return;
        uiElement.achievementClaimBtnTxt.text = claimBtnTxt;
        claimBtn.reward = reward;
        claimBtn.Initialize(achievement, achievementSystem, messageUI);
    }
}
