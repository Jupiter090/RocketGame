public class TimeUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        PointsCollision.plusTime = item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}