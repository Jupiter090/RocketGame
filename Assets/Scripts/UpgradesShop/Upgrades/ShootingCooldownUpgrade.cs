public class ShootingCooldownUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        ScriptReferences.instance.uiManager.shootingCooldown = item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}