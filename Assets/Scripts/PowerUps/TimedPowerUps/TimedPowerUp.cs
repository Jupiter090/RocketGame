using System.Collections.Generic;
using System.Linq;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using UnityEngine;
using UnityEngine.UI;

public abstract class TimedPowerUp : MonoBehaviour
{
    [HideInInspector] public int index = 0;
    bool isActive = false;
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
    }

    void Update()
    {
        RunPowerUp();
    }

    public virtual void ActivatePowerUp()
    {
        isActive = true;
        timeElapsed = 0f;
        index = amountOfPowerUpsActive;
        amountOfPowerUpsActive++;

        panel.SetActive(true);
    }

    void RunPowerUp()
    {
        if(!isActive) return;

        //When time has elapsed
        if(timeElapsed > time)
        {
            StopTimedPowerUp();
        }

        timeElapsed += Time.deltaTime;
        progressBar.fillAmount = 1 - timeElapsed / time;
        panelTransform.anchoredPosition = new Vector2(panelTransform.anchoredPosition.x, offsetFromBottom + panelTransform.rect.height * index);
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