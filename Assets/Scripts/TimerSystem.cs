using System;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class TimerSystem : MonoBehaviour
{
    [SerializeField] float timeLeft;
    [SerializeField] TMP_Text timerTxt;

    [SerializeField] GameOver gameOver;
    [SerializeField] AddedTimeUI addedTimeUI;
    [SerializeField] TouchControl touchControl;

    float timeElapsedSinceStart = 0f;

    public void StartTimer()
    {
        InvokeRepeating(nameof(RemoveTime), 0.1f, 0.1f);
    }

    public void RemoveTime()
    {
        //Removes 0.1 seconds from time
        timeLeft -= 0.1f;
        timeLeft = MathF.Round(timeLeft, 1);
        timeElapsedSinceStart += 0.1f;
    }
    
    public void AddTime(float amount, bool showAddedTimeText = false)
    {
        timeLeft += amount;
        if(!showAddedTimeText) return;
        addedTimeUI.SetAddedTimeTextVis(0.5f, amount);
    }

    public float GetTimePlayerSurvivedFor()
    {
        return timeElapsedSinceStart;
    }

    public void PauseTimer()
    {
        if (timeElapsedSinceStart == 0) return;
        
        CancelInvoke(nameof(RemoveTime));
    }
    
    public void UnpauseTimer()
    {
        if (timeElapsedSinceStart == 0) return;
        
        CancelInvoke(nameof(RemoveTime));
        InvokeRepeating(nameof(RemoveTime), 0.1f, 0.1f);
    }

    void Update()
    {   //Ends game once time has run out
        if(timeLeft <= 0 && !touchControl.HasEnded())
        {
            gameOver.OnGameOver();   
            return;
        }

        if(timeLeft <= 0) return;

        timerTxt.text = $"{timeLeft} s";
    }
}
