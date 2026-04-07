using UnityEngine;

public class MaxHealthUpgrade : Upgrade
{
    HealthManager healthManager;

    void Awake()
    {
        healthManager = FindAnyObjectByType<HealthManager>();
        if(healthManager == null)
        {
            Debug.LogAssertion("Couldn't find any HealthManager!");
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        healthManager.SetMaxHealth(item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}