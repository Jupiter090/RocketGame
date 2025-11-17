using System;
using TMPro;
using UnityEngine;

public class TimerSystem : MonoBehaviour
{
    public float timeLeft = 5;
    public TMP_Text timerTxt;

    public GameObject failScreenOverlay;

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
        //Ends game once time has ran out
        if(timeLeft <= 0)
        {
            ScriptReferences.instance.uiManager.SetOverlayActive(failScreenOverlay);
            TMP_Text scoreTxt = failScreenOverlay.transform.GetChild(1).GetComponent<TMP_Text>();
            scoreTxt.text = $"Score: {ScriptReferences.instance.uiManager.score}";
            TouchControl.hasEnded = true;
            return;
        }

        timerTxt.text = $"{timeLeft} s";
    }
}
