public class ScoreMultiplierPowerUpUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is ScoreMultiplierPowerUp);
        power.amount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
        FindAnyObjectByType<ScoreMultiplierManager>(findObjectsInactive: UnityEngine.FindObjectsInactive.Include).SetTime(15f);
    }
}