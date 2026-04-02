public class ArrowPowerUpManager : TimedPowerUp
{
    public override void ActivatePowerUp()
    {
        base.ActivatePowerUp();

        //Logic
        ScriptReferences.instance.uiManager.arrow.SetActive(true);
    }
    protected override void StopTimedPowerUp()
    {
        base.StopTimedPowerUp();
        ScriptReferences.instance.uiManager.arrow.SetActive(false);
    }
}