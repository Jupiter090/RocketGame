using System;

public class RegenPowerUpUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        power = ScriptReferences.instance.pointSpawner.powerUps.Find(powerUp => powerUp is RegenPowerUp);
        power.amount = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}