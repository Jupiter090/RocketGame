public class PointsSpawnUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        ScriptReferences.instance.pointSpawner.pointsAmount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}