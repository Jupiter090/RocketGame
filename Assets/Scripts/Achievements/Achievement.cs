using UnityEngine;

[System.Serializable]
public class Achievement
{
    [SerializeField] string achievementName;
    [SerializeField] StatType type;
    [SerializeField] int requirement;
    [SerializeField] int reward;
    public bool Unlocked { get; set; }
    public bool Claimed { get; set; }

    public StatType GetAchievementType()
    {
        return type;
    }

    public int GetRequirement()
    {
        return requirement;
    }

    public int GetReward()
    {
        return reward;
    }
    public string GetName()
    {
        return achievementName;
    }
}
