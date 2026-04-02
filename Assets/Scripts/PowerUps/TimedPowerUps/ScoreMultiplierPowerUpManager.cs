public class ScoreMultiplierManager : TimedPowerUp
{
    public override void ActivatePowerUp()
    {
        base.ActivatePowerUp();

        //Logic
        ScriptReferences.instance.uiManager.scoreMultiplier = 2;
    }

    protected override void StopTimedPowerUp()
    {
        base.StopTimedPowerUp();
        ScriptReferences.instance.uiManager.scoreMultiplier = 1;
    }

}