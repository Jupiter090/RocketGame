public class MoneyPowerUpUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is MoneyPowerUp);
        power.amount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}