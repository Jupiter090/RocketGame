using System.Linq;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EffectGiver : MonoBehaviour
{

    #region Speed Effect
    private bool isSpeedEffActive = false;
    private float speedEffTime = 0.0f;
    [SerializeField] private GameObject speedEffPanel;
    private RectTransform speedEffPanelTransform;
    [SerializeField] private Image speedEffProgressBar;
    //Time that has passed since the timer has started
    private float t = 0f;
    //UI
    private int speedEffIndex = 0;

    public void GivePlayerSpeedEffect(float time)
    {
        if (isSpeedEffActive)
        {
            t = 0;
            return;
        }

        //Activates speed effect
        isSpeedEffActive = true;
        speedEffTime = time;
        ScriptReferences.instance.touchControl.speedMultiplier *= 2;

        //UI
        speedEffPanel.SetActive(true);
        if(isScoreMultiActive) speedEffPanelTransform.anchoredPosition = new Vector3(speedEffPanelTransform.anchoredPosition.x, speedEffPanelTransform.anchoredPosition.y + 175);
        speedEffProgressBar.fillAmount = 1;
        //This is the algorithm that moves all of the other panels above this one
        scoreMultiIndex += !isScoreMultiActive ? 1 : 0;
        arrowUpgradeIndex += !isArrowUpgradeActive ? 1 : 0;
    }

    //Runs until the time of the speed effect is up
    private void RunSpeedEffect()
    {
        if (!isSpeedEffActive) return;
        if (t <= speedEffTime)
        {
            t += Time.deltaTime;
            //UI
            speedEffProgressBar.fillAmount = 1 - t / speedEffTime;

            //Moves this panel according in which order it was shown
            speedEffPanelTransform.anchoredPosition = new Vector3(speedEffPanelTransform.anchoredPosition.x, 100 + 175 * speedEffIndex);
        }
        else
        {
            t = 0;
            ScriptReferences.instance.touchControl.speedMultiplier /= 2;
            isSpeedEffActive = false;
            //UI
            speedEffPanel.SetActive(false);
            if(isScoreMultiActive && scoreMultiIndex !=0 && !(scoreMultiIndex-1==arrowUpgradeIndex && arrowUpgradeIndex==0 && isArrowUpgradeActive)) scoreMultiIndex--;
            if(isArrowUpgradeActive && arrowUpgradeIndex !=0 && !(arrowUpgradeIndex-1==scoreMultiIndex && scoreMultiIndex==0 && isScoreMultiActive)) arrowUpgradeIndex--;
        }
    }

    #endregion

    #region Time Power Up

    public void TimePowerUp()
    {
        ScriptReferences.instance.timerSystem.AddTime(10f);
        ScriptReferences.instance.uiManager.SetPlusSecondsTextVis(0.5f, 10f);
    }

    #endregion

    #region Score Multiplier
    private bool isScoreMultiActive = false;
    private float scoreMultiTime = 0.0f;
    [SerializeField] private GameObject scoreMultiPanel;
    private RectTransform scoreMultiPanelTransform;
    [SerializeField] private Image scoreMultiProgressBar;
    //Time that has passed since the timer has started
    private float t2 = 0f;
    //UI
    private int scoreMultiIndex;

    public void GivePlayerScoreMultiplier(float time)
    {
        if (isScoreMultiActive)
        {
            t2 = 0;
            scoreMultiTime = time;
            return;
        }

        //Activates speed effect
        isScoreMultiActive = true;
        scoreMultiTime = time;
        ScriptReferences.instance.uiManager.scoreMultiplier = 2;

        //UI
        scoreMultiPanel.SetActive(true);

        speedEffIndex += !isSpeedEffActive ? 1 : 0;
        arrowUpgradeIndex += !isArrowUpgradeActive ? 1 : 0;
    }

    //Runs until the time of the score mutliplier is up
    private void RunScoreMultiplier()
    {
        if (!isScoreMultiActive) return;
        if (t2 <= scoreMultiTime)
        {
            t2 += Time.deltaTime;
            //UI
            scoreMultiProgressBar.fillAmount = 1 - t2 / scoreMultiTime;
            //Moves this panel according in which order it was shown
            scoreMultiPanelTransform.anchoredPosition = new Vector3(scoreMultiPanelTransform.anchoredPosition.x, 100 + 175 * scoreMultiIndex);
        }
        //Deactivates the effect
        else
        {
            t2 = 0;
            isScoreMultiActive = false;
            ScriptReferences.instance.uiManager.scoreMultiplier = 1;
            //UI
            scoreMultiPanel.SetActive(false);
            if(isSpeedEffActive && speedEffIndex !=0 && !(speedEffIndex-1==arrowUpgradeIndex && arrowUpgradeIndex==0 && isArrowUpgradeActive)) speedEffIndex--;
            if(isArrowUpgradeActive && arrowUpgradeIndex !=0 && !(arrowUpgradeIndex-1==speedEffIndex && speedEffIndex==0 && isSpeedEffActive)) arrowUpgradeIndex--;
        }
    }

    #endregion

    #region Arrow Upgrade

    private bool isArrowUpgradeActive = false;
    public int timeArrowUpgradeBought = 0;
    private float timeArrowIsShownFor = 0f;
    private float timeElapsed = 0f;
    [SerializeField] private GameObject arrowUpgradePanel;
    private RectTransform arrowUpgradePanelTransform;
    [SerializeField] private Image arrowUpgradeProgressBar;
    //UI
    private int arrowUpgradeIndex = 0;


    public void ApplyArrowUpgrade()
    {
        if (isArrowUpgradeActive)
        {
            timeElapsed = 0f;
            arrowUpgradeProgressBar.fillAmount = 1;
            return;
        }
        isArrowUpgradeActive = true;
        timeArrowIsShownFor = timeArrowUpgradeBought;

        ScriptReferences.instance.uiManager.arrow.SetActive(true);
        arrowUpgradePanel.SetActive(true);
        arrowUpgradeProgressBar.fillAmount = 1;

        scoreMultiIndex += !isScoreMultiActive ? 1 : 0;
        speedEffIndex += !isSpeedEffActive ? 1 : 0;
    }

    public void RunArrowUpgrade()
    {
        if(!isArrowUpgradeActive) return;
        if(timeElapsed <= timeArrowIsShownFor)
        {
            timeElapsed += Time.deltaTime;
            //UI
            arrowUpgradeProgressBar.fillAmount = 1 - timeElapsed / timeArrowIsShownFor;
            arrowUpgradePanelTransform.anchoredPosition = new Vector3(arrowUpgradePanelTransform.anchoredPosition.x, 100 + 175 * arrowUpgradeIndex);
            return;
        }
        //When time has elapsed
        timeElapsed = 0;
        arrowUpgradePanel.SetActive(false);
        isArrowUpgradeActive = false;
        //Disables the arrow
        ScriptReferences.instance.uiManager.arrow.SetActive(false);
        if(isScoreMultiActive && scoreMultiIndex !=0 && !(scoreMultiIndex-1==speedEffIndex && speedEffIndex==0 && isSpeedEffActive)) scoreMultiIndex--;
        if(isSpeedEffActive && speedEffIndex !=0 && !(speedEffIndex-1==scoreMultiIndex && scoreMultiIndex==0 && isScoreMultiActive)) speedEffIndex--;
    }

    #endregion

    #region Point Spawn Power Up

    public void ApplySpawnPointPU()
    {
        ScriptReferences.instance.pointSpawner.SpawnPoints(5);
        ScriptReferences.instance.uiManager.ShowMessage("Spawned 5 points", 2);
        ScriptReferences.instance.uiManager.FindClosestPoint(ScriptReferences.instance.pointSpawner.points);
    }

    #endregion
    
    #region Money Power Up

    public void ApplyMoneyPU()
    {
        CurrencyManager.instance.AddMoney(5);
        ScriptReferences.instance.uiManager.ShowMessage("+5 <sprite=0>", 2);
    }

    #endregion

    void Start()
    {
        speedEffPanelTransform = speedEffPanel.GetComponent<RectTransform>();
        scoreMultiPanelTransform = scoreMultiPanel.GetComponent<RectTransform>();
        arrowUpgradePanelTransform = arrowUpgradePanel.GetComponent<RectTransform>();
    }

    void Update()
    {
        RunSpeedEffect();
        RunScoreMultiplier();
        RunArrowUpgrade();

        if(!isSpeedEffActive) speedEffIndex = 0;
        if(!isScoreMultiActive) scoreMultiIndex = 0;
        if(!isArrowUpgradeActive) arrowUpgradeIndex = 0;
    }
}
