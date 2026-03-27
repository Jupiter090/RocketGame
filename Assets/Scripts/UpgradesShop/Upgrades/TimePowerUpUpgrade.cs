public class TimePowerUpUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is TimePowerUp);
        power.amount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}