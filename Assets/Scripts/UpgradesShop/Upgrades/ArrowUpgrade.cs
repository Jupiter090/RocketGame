using UnityEngine;

public class ArrowUpgrade : Upgrade
{
    PointingArrowUI pointingArrowUI;

    void Awake()
    {
        pointingArrowUI = FindAnyObjectByType<PointingArrowUI>();

        if(pointingArrowUI == null)
        {
            Debug.LogAssertion("There wasn't any pointingArrowUI found!");
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is ArrowPowerUp);
        if(item.upgradeLevel == 5)
        {
            pointingArrowUI.ActivateArrow();
            power.amount = 0;
            return;
        }
        power.amount = item.upgradeLevel == 0 ? 0 : 5;
        FindAnyObjectByType<ArrowPowerUpManager>(findObjectsInactive: UnityEngine.FindObjectsInactive.Include).SetTime(item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}