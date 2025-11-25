using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public TMP_Text scoreTxt;
    public int score;
    public int scoreMultiplier;

    private GameObject player;

    public GameObject closestPoint;
    public TMP_Text closestDistanceTxt;

    public GameObject[] overlayPanels;

    public TMP_Text plusSecondsIndicator;
    private bool showPlusSecondsIndicator;
    float interval = 0.0f;
    float t = 0.0f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        //Sets score text
        score = 0;
        scoreMultiplier = 1;
        scoreTxt.text = $"Score: {score}";

        //This part is for when the scene is reloaded - IT'S REALLY IMPORTANT GAME DOESN'T WORK ON RELOAD WITHOUT THIS
        ScriptReferences.instance.ReassignVars();
        ScriptReferences.instance.pointSpawner.FindAllPoints();
        closestPoint = FindClosestPoint(ScriptReferences.instance.pointSpawner.points);

        showPlusSecondsIndicator = false;
    }

    void Update()
    {
        closestDistanceTxt.text = Math.Round(RecalculateDistanceToPoint(closestPoint)).ToString();
        ShowPlusSecondsText();
    }
    #region Score
    //Adds score
    public void AddScore()
    {
        score += 1 * scoreMultiplier;
        scoreTxt.text = $"Score: {score}";
    }
    #endregion

    #region Points Calculation

    /// <summary>
    /// Finds point which is closest to player
    /// </summary>
    /// <param name="points">List of all available points</param>
    /// <returns></returns>
    public GameObject FindClosestPoint(List<GameObject> points)
    {
        float smallestDistance = Vector2.Distance(points[0].transform.position, player.transform.position);
        GameObject closestPoint = points[0];

        for (int i = 1; i < points.Count; i++)
        {
            float currentDistance = Vector2.Distance(points[i].transform.position, player.transform.position);

            if (currentDistance < smallestDistance)
            {
                smallestDistance = currentDistance;
                closestPoint = points[i];
            }
        }
        return closestPoint;
    }

    /// <summary>
    /// Recalculates distance between player and closest point to it
    /// </summary>
    /// <param name="closestPoint"></param>
    /// <returns></returns>
    public float RecalculateDistanceToPoint(GameObject closestPoint)
    {
        float distance = Vector2.Distance(closestPoint.transform.position, player.transform.position);
        return distance;
    }

    #endregion

    #region UI

    /// <summary>
    /// Display an UI overlay
    /// </summary>
    /// <param name="overlay"></param>
    public void SetOverlayActive(GameObject overlay)
    {
        for (int i = 0; i < overlayPanels.Length; i++)
        {
            overlayPanels[i].SetActive(false);
        }

        overlay.SetActive(true);
    }

    public void OnRetryBtnClick()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        TouchControl.hasEnded = false;
    }

    public void OnMainMenuBtnClick()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    private void ShowPlusSecondsText()
    {
        if (showPlusSecondsIndicator)
        {

            if (t < interval)
            {
                float a = Mathf.Lerp(0, interval, t/interval);
                plusSecondsIndicator.color = new Color(plusSecondsIndicator.color.r, plusSecondsIndicator.color.g, plusSecondsIndicator.color.b, a);
                t += Time.deltaTime;
                return;
            }
            if(t < 2 * interval)
            {
                float a = Mathf.Lerp(interval, 0, (t-interval)/interval);
                plusSecondsIndicator.color = new Color(plusSecondsIndicator.color.r, plusSecondsIndicator.color.g, plusSecondsIndicator.color.b, a);
                t += Time.deltaTime;
                return;
            }
            plusSecondsIndicator.color = new Color(plusSecondsIndicator.color.r, plusSecondsIndicator.color.g, plusSecondsIndicator.color.b, 0);
            t=0;
            showPlusSecondsIndicator = false;
        }
    }

    public void SetPlusSecondsTextVis(float intervalF, float fillAmount)
    {
        interval = intervalF;
        plusSecondsIndicator.text = $"+ {fillAmount}s";
        showPlusSecondsIndicator = true;
    }



    #endregion
}
