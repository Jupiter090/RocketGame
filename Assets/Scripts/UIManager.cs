using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    //Score
    [Header("Score")]
    [SerializeField] TMP_Text scoreTxt;
    [SerializeField] int score = 0;
    [SerializeField] public int scoreMultiplier = 1;

    private GameObject player;

    //Closest point
    [Header("Closest point")]
    public GameObject closestPoint;
    [SerializeField] TMP_Text closestDistanceTxt;

    [Header("Overlays")]
    [SerializeField] List<GameObject> overlayPanels;

    [Header("Added time indicator")]
    [SerializeField] TMP_Text plusSecondsIndicator;
    bool showPlusSecondsIndicator = false;
    float timeToShowForPlusSecondsText = 0.0f;
    float timePlusSecondsTxtShownFor = 0.0f;

    [Space]
    [Header("Message")]
    private string message;
    private float messageTime;
    private bool showMessage;
    private float messageAppearanceTime = 0f;
    [SerializeField] private TMP_Text messageBox;

    [Space]
    [Header("Arrow")]
    public GameObject arrow;

    [Space]
    [Header("Fail screen")]
    [SerializeField] GameObject failScreenOverlay;
    public float moneyMultiplier = 1f;

    [Space]
    [Header("Health bar")]
    [SerializeField] GameObject healthIndicator;
    RectTransform healthIndicatorTransform;
    [SerializeField] GameObject healthPanel;
    bool changeHealthIndicator;
    float healthIndicatorScale;
    [SerializeField] float healthIndicatorChangeSpeed = 0.5f;

    [Space]
    [Header("Hit indicator")]
    [SerializeField] GameObject hitIndicator;
    RectTransform hitIndicatorTransform;
    Image hitIndicatorImg;
    [SerializeField] [Range(1f, 10f)] float hitIndicatorSpeed = 2f;
    [SerializeField] float indicatorScaleWhenShown = 1.25f;
    [SerializeField] float indicatorScaleWhenHidden = 1.75f;
    public enum DamageOrRegen{
        Damage,
        Regen
    }
    Dictionary<DamageOrRegen, Color> HealthChangeTypeToColor = new Dictionary<DamageOrRegen, Color>(){
        {DamageOrRegen.Damage, new Color(204f/255f, 51f/255f, 51f/255f)},
        {DamageOrRegen.Regen, new Color(57f/255f, 255f/255f, 51f/255f)}
    };

    [Space]
    [Header("Shooting")]
    [SerializeField] Button shootBtn;
    [SerializeField] GameObject loadingImgGO;
    bool isShootingOnCooldown;
    [Range(1f, 0.1f)] public float shootingCooldown = 1f;
    float shootingDisabledFor = 0f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        //Sets score text
        scoreTxt.text = $"Score: {score}";

        //This part is for when the scene is reloaded - IT'S REALLY IMPORTANT THE GAME DOESN'T WORK ON RELOAD WITHOUT THIS PART OF CODE
        ScriptReferences.instance.ReassignVars();
        ScriptReferences.instance.shopSystem.LoadArrays();
        ScriptReferences.instance.upgradeApplier.ApplyUpgrades();
        ScriptReferences.instance.pointSpawner.FindAllPoints();
        closestPoint = FindClosestPoint(ScriptReferences.instance.pointSpawner.points);

        //Health indicators components
        healthIndicatorTransform = healthIndicator.GetComponent<RectTransform>();
        hitIndicatorTransform = hitIndicator.GetComponent<RectTransform>();
        hitIndicatorImg = hitIndicator.GetComponent<Image>();
        }

    void Update()
    {
        closestDistanceTxt.text = Math.Round(RecalculateDistanceToPoint(closestPoint)).ToString();
        ShowPlusSecondsText();
        ShowMessageOnScreen();
        RotateArrow();
        ChangeHealthIndicatorSize();
        ShootingTimeOut();
    }
    #region Score
    //Adds score
    public void AddScore(int amount)
    {
        score += amount * scoreMultiplier;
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
        return points.OrderBy(p => Vector2.Distance(p.transform.position, player.transform.position)).First();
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
        if (!overlayPanels.Contains(overlay))
        {
            Debug.LogAssertion("This overlay isn't included in the overlay list!", overlay);
            return;
        }

        for (int i = 0; i < overlayPanels.Count; i++)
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

    void ShowPlusSecondsText()
    {
        if (!showPlusSecondsIndicator) return;
        if (timePlusSecondsTxtShownFor < timeToShowForPlusSecondsText / 2)
        {
            float a = Mathf.Lerp(0, 1, timePlusSecondsTxtShownFor/(timeToShowForPlusSecondsText/2));
            plusSecondsIndicator.color = new Color(plusSecondsIndicator.color.r, plusSecondsIndicator.color.g, plusSecondsIndicator.color.b, a);
            timePlusSecondsTxtShownFor += Time.deltaTime;
            return;
        }
        if(timePlusSecondsTxtShownFor < timeToShowForPlusSecondsText)
        {
            float a = Mathf.Lerp(1, 0, timePlusSecondsTxtShownFor/timeToShowForPlusSecondsText);
            plusSecondsIndicator.color = new Color(plusSecondsIndicator.color.r, plusSecondsIndicator.color.g, plusSecondsIndicator.color.b, a);
            timePlusSecondsTxtShownFor += Time.deltaTime;
            return;
        }
        plusSecondsIndicator.color = new Color(plusSecondsIndicator.color.r, plusSecondsIndicator.color.g, plusSecondsIndicator.color.b, 0);
        timePlusSecondsTxtShownFor=0;
        showPlusSecondsIndicator = false;
    }

    public void SetPlusSecondsTextVis(float intervalF, float fillAmount)
    {
        timeToShowForPlusSecondsText = intervalF;
        plusSecondsIndicator.text = $"+ {fillAmount}s";
        showPlusSecondsIndicator = true;
    }

    public void ShowMessage(string msg, float time)
    {
        showMessage = true;
        message = msg;
        messageTime = time;
        messageAppearanceTime = 0;
    }

    private void ShowMessageOnScreen()
    {
        if(!showMessage) return;

        if(messageAppearanceTime < messageTime/2)
        {
            messageBox.text = message;
            float a = Mathf.Lerp(0, 1, messageAppearanceTime/(messageTime/2));
            messageBox.color = new Color(messageBox.color.r, messageBox.color.g, messageBox.color.b, a);

            messageAppearanceTime += Time.deltaTime;
        }
        if(messageAppearanceTime < messageTime)
        {
            float a = Mathf.Lerp(1, 0, messageAppearanceTime/messageTime);
            messageBox.color = new Color(messageBox.color.r, messageBox.color.g, messageBox.color.b, a);

            messageAppearanceTime += Time.deltaTime;
        }
        else
        {
            messageBox.color = new Color(messageBox.color.r, messageBox.color.g, messageBox.color.b, 0);
            messageBox.text = string.Empty;
            messageAppearanceTime = 0f;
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

    public void UpdateHealthBarStatus()
    {
        float health = ScriptReferences.instance.healthManager.GetHealth();
        float maxHealth = ScriptReferences.instance.healthManager.maxHealth;
        healthPanel.SetActive(health != maxHealth);
        
        healthIndicatorScale = health / maxHealth;
        changeHealthIndicator = true;
    }

    public void ChangeHealthIndicatorSize()
    {
        if(!changeHealthIndicator) return;

        float nextY = Mathf.MoveTowards(healthIndicatorTransform.localScale.y, healthIndicatorScale, Time.deltaTime * healthIndicatorChangeSpeed);
        healthIndicatorTransform.localScale = new Vector3(healthIndicatorTransform.localScale.x, nextY, healthIndicatorTransform.localScale.z);

        changeHealthIndicator = !Mathf.Approximately(nextY, healthIndicatorScale);
    }

    public IEnumerator IndicateToPlayer(DamageOrRegen healtChangeType)
    {
        hitIndicatorImg.color = HealthChangeTypeToColor[healtChangeType];
        //The transition into the players screen
        while(hitIndicatorTransform.localScale.x > indicatorScaleWhenShown)
        {
            float scale = Mathf.MoveTowards(hitIndicatorTransform.localScale.x, indicatorScaleWhenShown, Time.deltaTime * hitIndicatorSpeed);
            hitIndicatorTransform.localScale = new Vector2(scale, scale);
            yield return null;
        }
        yield return new WaitForSeconds(0.1f);
        //The transition out of the players screen
        while(hitIndicatorTransform.localScale.x < indicatorScaleWhenHidden)
        {
            float scale = Mathf.MoveTowards(hitIndicatorTransform.localScale.x, indicatorScaleWhenHidden, Time.deltaTime * hitIndicatorSpeed);
            hitIndicatorTransform.localScale = new Vector2(scale, scale);
            yield return null;
        }
        yield break;
    }
    #endregion

    #region Shooting

    public void OnShootButtonClick()
    {
        player.GetComponent<ShootingLogic>().Shoot();
        isShootingOnCooldown = true;
        shootBtn.enabled = false;
        loadingImgGO.GetComponent<RectTransform>().localScale = Vector2.zero;

        AudioManager.instance.PlaySound("shoot");
    }

    void ShootingTimeOut()
    {
        if(!isShootingOnCooldown) return;
        //Once the time elapses
        if(shootingDisabledFor >= shootingCooldown)
        {
            isShootingOnCooldown = false;
            shootBtn.enabled = true;
            shootingDisabledFor = 0f;
            return;
        }
        float size = Mathf.Lerp(0, 1, shootingDisabledFor/shootingCooldown);
        loadingImgGO.GetComponent<RectTransform>().localScale = new Vector2(size, size);
        shootingDisabledFor += Time.deltaTime;
    }

    #endregion

    #region  Game Over Logic

    public void GameOver()
    {
        //Shows player fail screen
        ScriptReferences.instance.uiManager.SetOverlayActive(failScreenOverlay);
        TMP_Text scoreTxt = failScreenOverlay.transform.GetChild(1).GetComponent<TMP_Text>();
        scoreTxt.text = $"Score: {ScriptReferences.instance.uiManager.score}";
        //Stops player from moving the rocket to differnt direction
        TouchControl.hasEnded = true;
        //Stops playing rocket's sound
        AudioManager.instance.StopSound("rocketExhaust");
        //Adds money to player based on the score
        float money = MathF.Round(ScriptReferences.instance.uiManager.score * moneyMultiplier);
        CurrencyManager.instance.AddMoney(money);
    }

    #endregion

}