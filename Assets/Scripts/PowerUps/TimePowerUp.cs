using UnityEngine;

public class TimePowerUp : PowerUp
{
    TimerSystem timerSystem;

    void Awake()
    {
        timerSystem = FindAnyObjectByType<TimerSystem>();
        if(timerSystem == null)
        {
            Debug.LogAssertion("There wasn't any TimerSystem found!");
        }       
    }

    public override void ApplyPowerUp()
    {
        timerSystem.AddTime(10f, true);
    }
}