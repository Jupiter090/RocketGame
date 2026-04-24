using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] GameObject failScreenOverlay;
    Image failScreenImage;
    RectTransform failScreenTransform;
    
    //Stats
    [SerializeField] List<GameOverStat> stats;
    
    [SerializeField] ScoreLogic scoreLogic;
    [SerializeField] TimerSystem timerSystem;
    [SerializeField] KillCounter killCounter;
    [SerializeField] OverlaySystem overlaySystem;
    [SerializeField] TouchControl touchControl;

    [SerializeField] GameObject player;
    [SerializeField] GameObject dieParticles;
    [SerializeField] ParticlePool particlePool;

    const int FAIL_SCREEN_IMAGE_ALPHA = 130;
    const float SPEED_OF_SHOW_EFFECT = 5;
    const float SPEED_OF_STAT_DISPLAY_EFFECT = 2.5f;
    const float TIME_TO_DISPLAY_STAT_VALUE = 1f;

    public enum StatType
    {
        Score,
        TimeSurvivedFor,
        CurrencyGained,
        EnemiesKilled
    }
    Dictionary<StatType, float> statTypeToValue = new Dictionary<StatType, float>();
    public static event Action OnPlayerDied;

    void Awake()
    {
        failScreenImage = failScreenOverlay.GetComponent<Image>();
        failScreenTransform = failScreenOverlay.GetComponent<RectTransform>();
        
    }

    public void GameOver()
    {
        OnPlayerDied?.Invoke();
        //Gets values of stats
        statTypeToValue = new Dictionary<StatType, float>();
        statTypeToValue.Add(StatType.Score, scoreLogic.GetScore());
        statTypeToValue.Add(StatType.TimeSurvivedFor, timerSystem.GetTimePlayerSurvivedFor());
        statTypeToValue.Add(StatType.CurrencyGained, CurrencyManager.instance.GetAmountOfMoneyGainedInSession(scoreLogic.GetScore()));
        statTypeToValue.Add(StatType.EnemiesKilled, killCounter.GetAmountOfKills());

        //Stops player from moving the rocket to different direction
        touchControl.SetHasEnded(true);
        //Stops playing rocket's sound
        AudioManager.instance.StopSound("rocketExhaust");
        AudioManager.instance.PlaySound("enemyDie");
        //Adds money to player based on the score
        CurrencyManager.instance.AddMoney(scoreLogic.GetScore());
        
        //Shows player fail screen
        overlaySystem.SetOverlayActive(failScreenOverlay);
        StartCoroutine(ShowPanelBackground());
        StartCoroutine(ShowPanelContent());
    }

    IEnumerator ShowPanelBackground()
    {
        //Smoothly transitions the background alpha from not visible to visible
        failScreenImage.color = new Color(failScreenImage.color.r, failScreenImage.color.g, failScreenImage.color.g, 0);

        while (failScreenImage.color.a < FAIL_SCREEN_IMAGE_ALPHA/255f)
        {
            float alpha = Mathf.MoveTowards(failScreenImage.color.a, FAIL_SCREEN_IMAGE_ALPHA/255f, SPEED_OF_SHOW_EFFECT * Time.deltaTime);
            failScreenImage.color = new Color(failScreenImage.color.r, failScreenImage.color.g, failScreenImage.color.g, alpha);

            yield return null;
        }
    }
    IEnumerator ShowPanelContent()
    {
        //Smoothly enlarges the panel
        failScreenTransform.localScale = Vector2.zero;

        while (failScreenTransform.localScale.x < 1)
        {
            float size = Mathf.MoveTowards(failScreenTransform.localScale.x, 1, SPEED_OF_SHOW_EFFECT * Time.deltaTime);
            failScreenTransform.localScale = new Vector3(size, size, 1);

            yield return null;
        }

        StartCoroutine(DisplayStats());
    }

    IEnumerator DisplayStats()
    {
        foreach(GameOverStat stat in stats)
        {
            stat.statGo.SetActive(true);
            
            //Saves the original y position and moves it down by 75 so the effect can happen
            float y = stat.statTransform.anchoredPosition.y;
            stat.statTransform.anchoredPosition = new Vector2(stat.statTransform.anchoredPosition.x, y - 75);
            stat.highScoreGo.SetActive(false);

            Color txtColor = stat.statText.color;
            stat.statText.color = new Color(txtColor.r, txtColor.g, txtColor.b, 0);                
            float alpha = 0;
            while (stat.statText.color.a < 1)
            {
                alpha = Mathf.MoveTowards(alpha, 1, SPEED_OF_STAT_DISPLAY_EFFECT * Time.deltaTime);
                float yPos = Mathf.Lerp(y - 50, y, alpha / 1);

                stat.statText.color = new Color(txtColor.r, txtColor.g, txtColor.b, alpha);
                stat.statTransform.anchoredPosition = new Vector2(stat.statTransform.anchoredPosition.x, yPos);

                yield return null;
            }

            float value = statTypeToValue[stat.statType];
            yield return StartCoroutine(DisplayStatText(stat, value, value > PlayerPrefs.GetFloat(stat.statType.ToString())));
        }
    }

    IEnumerator DisplayStatText(GameOverStat stat, float value, bool isNewHighScore = false)
    {
        float displayValue = 0;
        stat.statText.text = stat.statDisplayText.Replace("[STAT]", displayValue.ToString());

        float time = 0f;
        while (time < TIME_TO_DISPLAY_STAT_VALUE)
        {
            displayValue = Mathf.Round(Mathf.Lerp(displayValue, value, time/TIME_TO_DISPLAY_STAT_VALUE));
            stat.statText.text = stat.statDisplayText.Replace("[STAT]", displayValue.ToString());
            time += Time.deltaTime;

            yield return null;
        }

        if (!isNewHighScore) yield break;
        AudioManager.instance.PlaySound("newHighScore");
        stat.highScoreGo.SetActive(true);
        stat.highScoreGo.AddComponent<HighScoreAnimation>();
        PlayerPrefs.SetFloat(stat.statType.ToString(), value);
    }
    
    #region Buttons
    public void OnRetryBtnClick()
    {
        AudioManager.instance.PlaySound("click");
        touchControl.SetHasEnded(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnMainMenuBtnClick()
    {
        AudioManager.instance.PlaySound("click");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    #endregion

    #region Player Die Effect
    void OnEnable()
    {
        OnPlayerDied += PlayerEffect;
    }

    void OnDisable()
    {
        OnPlayerDied -= PlayerEffect;
    }

    void PlayerEffect()
    {
        //Effect when the player dies
        player.transform.GetChild(0).gameObject.SetActive(false);
        GameObject particles = particlePool.SpawnParticle(dieParticles);
        particles.transform.position = player.transform.position;
        particlePool.DespawnParticle(particles, 2f);
    }
    #endregion
}