public class ArrowUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is ArrowPowerUp);
        if(item.upgradeLevel == 5)
        {
            ScriptReferences.instance.uiManager.arrow.SetActive(true);
            power.amount = 0;
            return;
        }
        power.amount = item.upgradeLevel == 0 ? 0 : 5;
        ScriptReferences.instance.effectGiver.arrowPowerUpTime = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}