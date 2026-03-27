using UnityEngine;

public class MoneyPowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        CurrencyManager.instance.AddMoney(5);
        ScriptReferences.instance.uiManager.ShowMessage("+5 <sprite=0>", 2);
    }
}