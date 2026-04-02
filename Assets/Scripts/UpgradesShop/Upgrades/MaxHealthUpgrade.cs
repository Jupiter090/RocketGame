public class MaxHealthUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        ScriptReferences.instance.healthManager.maxHealth = item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}