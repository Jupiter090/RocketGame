using UnityEngine;

public class SpeedMultiplierUpgrade : Upgrade
{
    TouchControl touchControl;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        touchControl = FindAnyObjectByType<TouchControl>();
        if(touchControl == null)
        {
            Debug.LogAssertion("There wasn't any TouchControl found!");
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        touchControl.SetSpeedMultiplier(item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}