using UnityEngine;

public class TutorialPowerUp : PowerUp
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
        messageUI.ShowMessage("Power-ups may help you with your playthrough.", SHOW_MESSAGE_FOR);
    }
}