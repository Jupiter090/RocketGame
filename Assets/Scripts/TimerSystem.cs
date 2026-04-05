using System;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class TimerSystem : MonoBehaviour
{
    public float timeLeft;
    public TMP_Text timerTxt;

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
    
    public void AddTime(float amount, bool showAddedTimeText = false)
    {
        timeLeft += amount;
        if(!showAddedTimeText) return;
        ScriptReferences.instance.uiManager.SetPlusSecondsTextVis(0.5f, amount);
    }

    void Update()
    {   //Ends game once time has ran out
        if(timeLeft <= 0 && !TouchControl.hasEnded)
        {
            ScriptReferences.instance.uiManager.GameOver();   
            return;
        }

        if(timeLeft <= 0) return;

        timerTxt.text = $"{timeLeft} s";
    }
}
