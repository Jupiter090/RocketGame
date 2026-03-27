public class RegenPowerUp : PowerUp
{
    public int healthToRegenerate = 0;
    public override void ApplyPowerUp()
    {
        ScriptReferences.instance.healthManager.AddHealth(healthToRegenerate);
    }
}