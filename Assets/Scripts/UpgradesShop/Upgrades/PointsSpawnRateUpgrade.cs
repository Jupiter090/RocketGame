using UnityEngine;

public class PointsSpawnUpgrade : Upgrade
{
    PointsSpawner pointsSpawner;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        pointsSpawner = FindAnyObjectByType<PointsSpawner>();
        if(pointsSpawner == null)
        {
            Debug.LogAssertion("There wasn't any PointsSpawner found!");
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
       pointsSpawner.SetPointsAmount((int)item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}