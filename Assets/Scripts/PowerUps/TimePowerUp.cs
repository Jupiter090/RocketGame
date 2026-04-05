using UnityEngine;

public class TimePowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        ScriptReferences.instance.timerSystem.AddTime(10f, true);
    }
}