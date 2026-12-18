using UnityEngine;

namespace UpgradesShop.Upgrades
{
    public class AimAssistPercentage : Upgrade
    {
        ShootingLogic shootingLogic;

        protected override void SetVariables()
        {
            if (isMainMenu) return;
            
            shootingLogic = FindAnyObjectByType<ShootingLogic>();

            if (shootingLogic == null)
            {
                Debug.LogAssertion("Couldn't find any ShootingLogic!");
            }
        }

        public override void ApplyUpgrade()
        {
            base.ApplyUpgrade();
            
            shootingLogic.SetAimAssistPercentage(item.itemBlueprint.levelAffection[item.upgradeLevel]/100f); //Divided by 100 to get the decimal value of the percentage
        }
    }
}