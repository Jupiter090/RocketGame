using System.Linq;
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
        }
        else
        {
            t = 0;
            ScriptReferences.instance.touchControl.speedMultiplier /= 2;
            isSpeedEffActive = false;
            //UI
            speedEffPanel.SetActive(false);
        }

        //UI things
        if(speedEffPanelTransform.anchoredPosition.y != 100 && !isScoreMultiActive)
        {
            speedEffPanelTransform.anchoredPosition = new Vector3(speedEffPanelTransform.anchoredPosition.x, speedEffPanelTransform.anchoredPosition.y - 175);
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
        //Moves the panel up if the other panels are already active
        if(isSpeedEffActive) scoreMultiPanelTransform.anchoredPosition = new Vector2(scoreMultiPanelTransform.anchoredPosition.x, scoreMultiPanelTransform.anchoredPosition.y + 175);
        scoreMultiProgressBar.fillAmount = 1;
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
        }
        //Deactivates the effect
        else
        {
            t2 = 0;
            isScoreMultiActive = false;
            ScriptReferences.instance.uiManager.scoreMultiplier = 1;
            //UI
            scoreMultiPanel.SetActive(false);
        }

        //UI things
        if(scoreMultiPanelTransform.anchoredPosition.y != 100 && !isSpeedEffActive)
        {
            scoreMultiPanelTransform.anchoredPosition = new Vector2(scoreMultiPanelTransform.anchoredPosition.x, scoreMultiPanelTransform.anchoredPosition.y - 175);
        }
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
    }

    void Update()
    {
        RunSpeedEffect();
        RunScoreMultiplier();
    }
}
