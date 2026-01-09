using System;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class TimerSystem : MonoBehaviour
{
    public float timeLeft;
    public TMP_Text timerTxt;

    public GameObject failScreenOverlay;

    public float moneyMultiplier = 1f;

    public void StartTimer()
    {
        InvokeRepeating(nameof(RemoveTime), 0.1f, 0.1f);
    }

    public void RemoveTime()
    {
        //Removes 0.1 seconds from time
        timeLeft -= 0.1f;
        timeLeft = MathF.Round(timeLeft, 1);
    }
    
    public void AddTime(float amount)
    {
        timeLeft += amount;
    }

    void Update()
    {
        if(timeLeft <= 0 && !TouchControl.hasEnded)
        {
            float money = MathF.Round(ScriptReferences.instance.uiManager.score * moneyMultiplier);
            CurrencyManager.instance.AddMoney(money);
        }

        //Ends game once time has ran out
        if(timeLeft <= 0)
        {
            //Shows player fail screen
            ScriptReferences.instance.uiManager.SetOverlayActive(failScreenOverlay);
            TMP_Text scoreTxt = failScreenOverlay.transform.GetChild(1).GetComponent<TMP_Text>();
            scoreTxt.text = $"Score: {ScriptReferences.instance.uiManager.score}";
            //Stops player from moving the rocket to differnt direction
            TouchControl.hasEnded = true;
            //Stops playing rocket's sound
            AudioManager.instance.StopSound("rocketExhaust");
            //Adds money to player based on the score
            return;
        }

        timerTxt.text = $"{timeLeft} s";
    }
}
