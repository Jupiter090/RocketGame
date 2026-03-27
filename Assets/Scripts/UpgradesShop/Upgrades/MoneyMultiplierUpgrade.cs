public class MoneyMultiplierUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        ScriptReferences.instance.uiManager.moneyMultiplier = item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}