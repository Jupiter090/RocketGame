using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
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

    //Show message
    private string message;
    private float messageTime;
    private bool showMessage;
    private float messageAppearencaTime = 0f;
    [SerializeField] private TMP_Text messageBox;

    //Arrow
    [SerializeField] public GameObject arrow;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        //Sets score text
        score = 0;
        scoreMultiplier = 1;
        scoreTxt.text = $"Score: {score}";

        //This part is for when the scene is reloaded - IT'S REALLY IMPORTANT THE GAME DOESN'T WORK ON RELOAD WITHOUT THIS PART OF CODE
        ScriptReferences.instance.ReassignVars();
        ScriptReferences.instance.shopSystem.LoadArrays();
        ScriptReferences.instance.upgradeApplier.ApplyUpgrades();
        ScriptReferences.instance.pointSpawner.FindAllPoints();
        closestPoint = FindClosestPoint(ScriptReferences.instance.pointSpawner.points);

        showPlusSecondsIndicator = false;
        }

    void Update()
    {
        closestDistanceTxt.text = Math.Round(RecalculateDistanceToPoint(closestPoint)).ToString();
        ShowPlusSecondsText();
        ShowMessageOnScreen();
        RotateArrow();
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
        AudioManager.instance.PlaySound("click");
    }

    public void OnMainMenuBtnClick()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        AudioManager.instance.PlaySound("click");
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

    public void ShowMessage(string mess, float time)
    {
        showMessage = true;
        message = mess;
        messageTime = time;
        messageAppearencaTime = 0;
    }

    private void ShowMessageOnScreen()
    {
        if(!showMessage) return;

        if(messageAppearencaTime < messageTime / 2)
        {
            messageBox.text = message;
            float a = Mathf.Lerp(0, 1, messageAppearencaTime/messageTime);
            messageBox.color = new Color(messageBox.color.r, messageBox.color.g, messageBox.color.b, a);

            messageAppearencaTime += Time.deltaTime;
        }
        else if(messageAppearencaTime < messageTime)
        {
            float a = Mathf.Lerp(1, 0, messageAppearencaTime/messageTime);
            messageBox.color = new Color(messageBox.color.r, messageBox.color.g, messageBox.color.b, a);

            messageAppearencaTime += Time.deltaTime;
        }
        else
        {
            messageBox.color = new Color(messageBox.color.r, messageBox.color.g, messageBox.color.b, 0);
            messageBox.text = String.Empty;
            messageAppearencaTime = 0f;
            showMessage = false;
        }
    }

    private void RotateArrow()
    {
        if(!arrow.activeInHierarchy) return;

        Vector2 dir = closestPoint.transform.position - player.transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        arrow.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    #endregion
}