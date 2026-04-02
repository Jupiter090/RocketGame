public class ScoreMultiplierPowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        FindAnyObjectByType<ScoreMultiplierManager>(findObjectsInactive: UnityEngine.FindObjectsInactive.Include).ActivatePowerUp();
    }
}