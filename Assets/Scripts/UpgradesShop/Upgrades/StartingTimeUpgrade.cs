using UnityEngine;
using UnityEngine.SceneManagement;

public class StartingTimeUpgrade : Upgrade
{
    TimerSystem timerSystem;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        timerSystem = FindAnyObjectByType<TimerSystem>();
        Debug.Log(timerSystem);
        if(timerSystem == null)
        {
            Debug.LogAssertion("There wasn't any TimerSystem found!");
        }       
    }
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();

        timerSystem.AddTime(item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}