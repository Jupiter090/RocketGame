using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class TimedPowerUp : MonoBehaviour
{
    [HideInInspector] public int index = 0;
    protected bool isActive = false;
    public static int amountOfPowerUpsActive = 0;
    public static List<TimedPowerUp> timedPowerUps = new();

    //UI
    [SerializeField] GameObject panel;
    RectTransform panelTransform;
    [SerializeField] Image progressBar;
    readonly int offsetFromBottom = 300;

    //Time
    protected float time;
    protected float timeElapsed;

    void Start()
    {
        panelTransform = panel.GetComponent<RectTransform>();
        timedPowerUps.Add(this);
        gameObject.SetActive(false);
    }

    public virtual void ActivatePowerUp()
    {
        timeElapsed = 0f;
        if(!isActive) index = amountOfPowerUpsActive;
        if(!isActive) amountOfPowerUpsActive++;
        isActive = true;

        panel.SetActive(true);
        StartCoroutine(RunPowerUp());
    }

    IEnumerator RunPowerUp()
    {
        while(timeElapsed < time)
        {
            timeElapsed += Time.deltaTime;
            progressBar.fillAmount = 1 - timeElapsed / time;
            panelTransform.anchoredPosition = new Vector2(panelTransform.anchoredPosition.x, offsetFromBottom + panelTransform.rect.height * index);
            yield return null;

        }
        //When time has elapsed
        StopTimedPowerUp();

        
    }

    protected virtual void StopTimedPowerUp()
    {
        isActive = false;
        panel.SetActive(false);
        timeElapsed = 0f;

        foreach(TimedPowerUp pu in timedPowerUps)
        {
            if(pu.index < this.index) continue;
            pu.index--;
        }
        index = 0;
        amountOfPowerUpsActive--;
    }

    public void SetTime(float timeToSet)
    {
        if(timeToSet <= 0){Debug.Log($"Tried to set time of {timeToSet}s for a timed power up!"); return;}
    
        time = timeToSet;
    }

}