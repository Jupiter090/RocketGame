public class SpeedPowerUpManager : TimedPowerUp
{
    public override void ActivatePowerUp()
    {
        base.ActivatePowerUp();

        //Logic
        ScriptReferences.instance.touchControl.speedMultiplier *= 2;
    }

    protected override void StopTimedPowerUp()
    {
        base.StopTimedPowerUp();

        ScriptReferences.instance.touchControl.speedMultiplier /= 2;
    }
}