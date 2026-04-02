public class SpeedPowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        FindFirstObjectByType<SpeedPowerUpManager>(findObjectsInactive: UnityEngine.FindObjectsInactive.Include).ActivatePowerUp();
    }

}