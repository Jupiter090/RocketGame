using UnityEngine;

public class ArrowPowerUpManager : TimedPowerUp
{
    [SerializeField] PointingArrowUI pointingArrowUI;

    public override void ActivatePowerUp()
    {
        base.ActivatePowerUp();

        //Logic
        pointingArrowUI.ActivateArrow();
    }
    protected override void StopTimedPowerUp()
    {
        base.StopTimedPowerUp();
        pointingArrowUI.DeactivateArrow();
    }
}