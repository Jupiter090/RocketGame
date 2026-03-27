public class PointSpawnPowerUpUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is PointSpawnPowerUp);
        power.amount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}