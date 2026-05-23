using Achievements;
using UnityEngine;
using UnityEngine.Serialization;

public class ClaimBtn : MonoBehaviour
{
    [FormerlySerializedAs("Reward")]
    public int reward;

    Achievement achievement;
    AchievementSystem achievementSystem;
    MessageUI messageUI;

    public void Initialize(Achievement achievement, AchievementSystem achievementSystem, MessageUI messageUI)
    {
        this.achievement = achievement;
        this.achievementSystem = achievementSystem;
        this.messageUI = messageUI;
    }

    public void OnClaimBtnClick()
    {
        //Button's functionality
        CurrencyManager.instance.AddMoney(reward);
        achievement.Claimed = true;
        gameObject.SetActive(false);
        AudioManager.instance.PlaySound("moneyUsed");
        
        messageUI.ShowMessage($"+{reward}<sprite=0>", 1f, true);

        //Save achievements
        AchievementSaveSystem.SaveAchievements(achievementSystem.GetAchievementLevelsGained(), achievementSystem.GetAchievements());
    }
}
