using UnityEngine;

public class ShootingCooldownUpgrade : Upgrade
{
    ShootingUI shootingUI;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        shootingUI = FindAnyObjectByType<ShootingUI>();
        if(shootingUI == null)
        {
            Debug.LogAssertion("Couldn't find any ShootingUI!");
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        shootingUI.SetCooldown(item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}