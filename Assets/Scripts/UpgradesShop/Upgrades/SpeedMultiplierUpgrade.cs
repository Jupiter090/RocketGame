public class SpeedMultiplierUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        ScriptReferences.instance.touchControl.speedMultiplier = item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}