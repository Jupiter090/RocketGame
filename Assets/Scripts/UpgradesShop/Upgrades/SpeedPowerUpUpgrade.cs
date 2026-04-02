public class SpeedPowerUpUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is SpeedPowerUp);
        power.amount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
        FindAnyObjectByType<SpeedPowerUpManager>(findObjectsInactive: UnityEngine.FindObjectsInactive.Include).SetTime(5f);
    }
}