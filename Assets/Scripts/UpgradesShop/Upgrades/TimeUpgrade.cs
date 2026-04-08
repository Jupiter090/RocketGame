using UnityEngine;

public class TimeUpgrade : Upgrade
{
    PointsSpawner pointsSpawner;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        pointsSpawner = FindAnyObjectByType<PointsSpawner>();
        if(pointsSpawner == null)
        {
            Debug.LogAssertion("Couldn't find any PointsSpawner!");
        }
    }
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        pointsSpawner.SetAddedTime(item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}