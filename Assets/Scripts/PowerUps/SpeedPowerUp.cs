public class SpeedPowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        ScriptReferences.instance.effectGiver.ActivateSpeedPowerUp();
    }
}