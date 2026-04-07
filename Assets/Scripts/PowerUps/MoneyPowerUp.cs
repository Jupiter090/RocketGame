using UnityEngine;

public class MoneyPowerUp : PowerUp
{
    MessageUI messageUI;
    const float SHOW_MESSAGE_FOR = 1f;

    void Awake()
    {
        messageUI = FindAnyObjectByType<MessageUI>();
        if(messageUI == null)
        {
            Debug.LogAssertion("Couldn't find any MessageUI!");
        }       
    }

    public override void ApplyPowerUp()
    {
        CurrencyManager.instance.AddMoney(5);
        messageUI.ShowMessage("+5 <sprite=0>", SHOW_MESSAGE_FOR);
    }
}