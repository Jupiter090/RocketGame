using System.Linq;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EffectGiver : MonoBehaviour
{
    private bool isArrowPowerUpActive = false;
    private bool isSpeedPowerUpActive = false;
    private bool isScoreMultiplierPowerUpActive = false;

    [SerializeField] private GameObject arrowPowerUpPanel;
    [SerializeField] private GameObject speedPowerUpPanel;
    [SerializeField] private GameObject scoreMultiplierPowerUpPanel;

    private RectTransform arrowPowerUpPanelTransform;
    private RectTransform speedPowerUpPanelTransform;
    private RectTransform scoreMultiplierPowerUpPanelTransform;

    [SerializeField] private Image arrowPowerUpProgressBar;
    [SerializeField] private Image speedPowerUpProgressBar;
    [SerializeField] private Image scoreMultiplierPowerUpProgressBar;

    private int arrowPowerUpIndex = 0;
    private int speedPowerUpIndex = 0;
    private int scoreMultiplierPowerUpIndex = 0;

    //Times based on how long the effect will last
    public float arrowPowerUpTime;
    public float speedPowerUpTime;
    public float scoreMultiplierPowerUpTime;

    private float arrowPowerUpTimeElapsed = 0f;
    private float speedPowerUpTimeElapsed = 0f;
    private float scoreMultiplierPowerUpTimeElapsed = 0f;

    private void Start()
    {
        arrowPowerUpPanelTransform = arrowPowerUpPanel.GetComponent<RectTransform>();
        speedPowerUpPanelTransform = speedPowerUpPanel.GetComponent<RectTransform>();
        scoreMultiplierPowerUpPanelTransform = scoreMultiplierPowerUpPanel.GetComponent<RectTransform>();
    }

    private void Update()
    {
        RunArrowPowerUp();
        RunScoreMultiplierPowerUp();
        RunSpeedPowerUp();
    }

    public void ActivateArrowPowerUp()
    {
        //Init
        isArrowPowerUpActive = true;
        arrowPowerUpTimeElapsed = 0f;

        //Logic
        ScriptReferences.instance.uiManager.arrow.SetActive(true);

        //UI
        arrowPowerUpPanel.SetActive(true);
        arrowPowerUpIndex += isSpeedPowerUpActive ? 1 : 0;
        arrowPowerUpIndex += isScoreMultiplierPowerUpActive ? 1 : 0;
    }
    public void ActivateSpeedPowerUp()
    {
        //Init
        isSpeedPowerUpActive = true;
        speedPowerUpTimeElapsed = 0f;

        //Logic
        ScriptReferences.instance.touchControl.speedMultiplier *= 2;
        
        //UI
        speedPowerUpPanel.SetActive(true);
        scoreMultiplierPowerUpIndex += isScoreMultiplierPowerUpActive ? 1 : 0;
        scoreMultiplierPowerUpIndex += isArrowPowerUpActive ? 1 : 0;
    }
    public void ActivateScoreMultiplierPowerUp()
    {
        //Init
        isScoreMultiplierPowerUpActive = true;
        scoreMultiplierPowerUpTimeElapsed = 0f;

        //Logic
        ScriptReferences.instance.uiManager.scoreMultiplier = 2;

        //UI
        scoreMultiplierPowerUpPanel.SetActive(true);
        scoreMultiplierPowerUpIndex += isArrowPowerUpActive ? 1 : 0;
        scoreMultiplierPowerUpIndex += isSpeedPowerUpActive ? 1 : 0;
    }

    private void RunArrowPowerUp()
    {
        if(!isArrowPowerUpActive) return;

        //The effect time has elapsed
        if(arrowPowerUpTimeElapsed > arrowPowerUpTime)
        {
            isArrowPowerUpActive = false;
            ScriptReferences.instance.uiManager.arrow.SetActive(false);
            arrowPowerUpPanel.SetActive(false);
            arrowPowerUpTimeElapsed = 0f;

            speedPowerUpIndex -= speedPowerUpIndex > arrowPowerUpIndex ? 1 : 0;
            scoreMultiplierPowerUpIndex -= scoreMultiplierPowerUpIndex > arrowPowerUpIndex ? 1 : 0;
            arrowPowerUpIndex = 0;
            return;
        }
        arrowPowerUpTimeElapsed += Time.deltaTime;
        arrowPowerUpProgressBar.fillAmount = 1 - arrowPowerUpTimeElapsed / arrowPowerUpTime;
        //Moves the panel up and down based on the other effects active
        arrowPowerUpPanelTransform.anchoredPosition = new Vector2(arrowPowerUpPanelTransform.anchoredPosition.x, 100 + 175 * arrowPowerUpIndex);
    }

    private void RunSpeedPowerUp()
    {
        if(!isSpeedPowerUpActive) return;

        //The effect time has elapsed
        if(speedPowerUpTimeElapsed > speedPowerUpTime)
        {
            isSpeedPowerUpActive = false;
            ScriptReferences.instance.touchControl.speedMultiplier /= 2;
            speedPowerUpPanel.SetActive(false);
            speedPowerUpTimeElapsed = 0f;

            arrowPowerUpIndex -= arrowPowerUpIndex > speedPowerUpIndex ? 1 : 0;
            scoreMultiplierPowerUpIndex -= scoreMultiplierPowerUpIndex > speedPowerUpIndex ? 1 : 0;
            speedPowerUpIndex = 0;
            return;
        }
        speedPowerUpTimeElapsed += Time.deltaTime;
        speedPowerUpProgressBar.fillAmount = 1 -speedPowerUpTimeElapsed / speedPowerUpTime;
        //Moves the panel up and down based on the other effects active
        speedPowerUpPanelTransform.anchoredPosition = new Vector2(speedPowerUpPanelTransform.anchoredPosition.x, 100 + 175 * speedPowerUpIndex);
    }

    private void RunScoreMultiplierPowerUp()
    {
        if(!isScoreMultiplierPowerUpActive) return;

        //The effect time has elapsed
        if(scoreMultiplierPowerUpTimeElapsed > scoreMultiplierPowerUpTime)
        {
            isScoreMultiplierPowerUpActive = false;
            ScriptReferences.instance.uiManager.scoreMultiplier = 1;
            scoreMultiplierPowerUpPanel.SetActive(false);
            scoreMultiplierPowerUpTimeElapsed = 0f;

            arrowPowerUpIndex -= arrowPowerUpIndex > scoreMultiplierPowerUpIndex ? 1 : 0;
            speedPowerUpIndex -= speedPowerUpIndex > scoreMultiplierPowerUpIndex ? 1 : 0;
            scoreMultiplierPowerUpIndex = 0;
            return;
        }
        scoreMultiplierPowerUpTimeElapsed += Time.deltaTime;
        scoreMultiplierPowerUpProgressBar.fillAmount = 1 - scoreMultiplierPowerUpTimeElapsed / scoreMultiplierPowerUpTime;
        //Moves the panel up and down based on the other effects active
        scoreMultiplierPowerUpPanelTransform.anchoredPosition = new Vector2(scoreMultiplierPowerUpPanelTransform.anchoredPosition.x, 100 + 175 * scoreMultiplierPowerUpIndex);
    }
}