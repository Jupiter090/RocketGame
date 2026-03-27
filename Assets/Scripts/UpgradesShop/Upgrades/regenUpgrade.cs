public class RegenUpgrade : Upgrade
{
    RegenPowerUp regen;
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        regen = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is RegenPowerUp) as RegenPowerUp;
        regen.healthToRegenerate = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}