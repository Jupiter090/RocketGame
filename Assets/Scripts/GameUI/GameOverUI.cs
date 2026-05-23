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
    
    [SerializeField] TouchControl touchControl;
    [SerializeField] OverlaySystem overlaySystem;

    [SerializeField] GameObject player;
    [SerializeField] GameObject dieParticles;
    [SerializeField] ParticlePool particlePool;
    [SerializeField] AchievementSystem achievementSystem;
    [SerializeField] GameOver gameOver;

    const int FAIL_SCREEN_IMAGE_ALPHA = 130;
    const float SPEED_OF_SHOW_EFFECT = 5;
    const float SPEED_OF_STAT_DISPLAY_EFFECT = 2.5f;
    const float TIME_TO_DISPLAY_STAT_VALUE = 1f;

    void Awake()
    {
        failScreenImage = failScreenOverlay.GetComponent<Image>();
        failScreenTransform = failScreenOverlay.GetComponent<RectTransform>();
    }

    public void ShowGameOverScreen()
    {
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

            //Check if any achievements have been unlocked
            float value = gameOver.statTypeToValue[stat.statType];
            if(SceneManager.GetActiveScene() != SceneManager.GetSceneByName("Tutorial")) achievementSystem.CheckForAchievementUnlock(stat.statType, (int)value);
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
        global::GameOver.OnPlayerDied += PlayerEffect;
    }

    void OnDisable()
    {
        global::GameOver.OnPlayerDied -= PlayerEffect;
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

public enum StatType
{
    Score,
    TimeSurvivedFor,
    CurrencyGained,
    EnemiesKilled
}