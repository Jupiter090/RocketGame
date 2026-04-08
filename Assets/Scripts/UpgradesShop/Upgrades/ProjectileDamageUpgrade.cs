using UnityEngine;

public class ProjectileDamageUpgrade : Upgrade
{
    GameObject player;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        player = GameObject.FindGameObjectWithTag("Player");
        if(player == null)
        {
            Debug.LogAssertion("Couldn't find player!", gameObject);
        }
    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        player.GetComponent<ShootingLogic>().projectileDamage = (int)item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}