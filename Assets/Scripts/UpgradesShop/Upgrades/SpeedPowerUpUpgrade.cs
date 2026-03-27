public class SpeedPowerUpUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is SpeedPowerUp);
        power.amount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
        ScriptReferences.instance.effectGiver.speedPowerUpTime = 5f;
    }
}