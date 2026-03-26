using UnityEngine;

public class TimePowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        ScriptReferences.instance.timerSystem.AddTime(10f);
        ScriptReferences.instance.uiManager.SetPlusSecondsTextVis(0.5f, 10f);
    }
}