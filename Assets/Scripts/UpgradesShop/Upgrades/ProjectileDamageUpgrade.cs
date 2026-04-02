using UnityEngine;

public class ProjectileDamageUpgrade : Upgrade
{
    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        GameObject.FindGameObjectWithTag("Player").GetComponent<ShootingLogic>().projectileDamage = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}