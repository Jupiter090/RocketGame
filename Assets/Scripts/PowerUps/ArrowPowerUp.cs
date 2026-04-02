public class ArrowPowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        FindFirstObjectByType<ArrowPowerUpManager>(findObjectsInactive: UnityEngine.FindObjectsInactive.Include).ActivatePowerUp();
    }
}