public class StartingTimeUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        ScriptReferences.instance.timerSystem.AddTime(item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}