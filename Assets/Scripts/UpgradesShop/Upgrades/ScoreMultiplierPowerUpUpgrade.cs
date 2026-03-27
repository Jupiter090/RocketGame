public class ScoreMultiplierPowerUpUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is ScoreMultiplierPowerUp);
        ScriptReferences.instance.effectGiver.scoreMultiplierPowerUpTime = 15;
        power.amount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}