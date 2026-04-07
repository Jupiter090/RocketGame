using UnityEngine;

public class ScoreMultiplierManager : TimedPowerUp
{
    [SerializeField] ScoreLogic scoreLogic;

    public override void ActivatePowerUp()
    {
        base.ActivatePowerUp();

        //Logic
       scoreLogic.SetScoreMultiplier(2);
    }

    protected override void StopTimedPowerUp()
    {
        base.StopTimedPowerUp();
        scoreLogic.SetScoreMultiplier(1);
    }

}