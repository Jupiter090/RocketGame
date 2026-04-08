using UnityEngine;

public class SpeedPowerUpManager : TimedPowerUp
{
    TouchControl touchControl;

    void Awake()
    {
        touchControl = FindAnyObjectByType<TouchControl>();
        if(touchControl == null)
        {
            Debug.LogAssertion("There wasn't any TouchControl found!");
        }
    }

    public override void ActivatePowerUp()
    {
        //Logic
        if(!isActive) touchControl.SetSpeedMultiplier(touchControl.GetSpeedMultiplier() * 2);

        base.ActivatePowerUp();
    }

    protected override void StopTimedPowerUp()
    {
        base.StopTimedPowerUp();

        touchControl.SetSpeedMultiplier(touchControl.GetSpeedMultiplier() / 2);
    }
}