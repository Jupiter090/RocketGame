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
    [Space]
    [Header("Message")]
    private string message;
    private float messageTime;
    private bool showMessage;
    private float messageAppearencaTime = 0f;
    [SerializeField] private TMP_Text messageBox;

    //Arrow
    [Space]
    [Header("Arrow")]
    [SerializeField] public GameObject arrow;

    //Fail screen
    [Space]
    [Header("Fail screen")]
    public GameObject failScreenOverlay;
    public float moneyMultiplier = 1f;

    //Health bar
    [Space]
    [Header("Health bar")]
    [SerializeField] private GameObject healthIndicator;
    private RectTransform healthIndicatorTransform;
    [SerializeField] private GameObject healthPanel;
    private bool changeHealthIndicator;
    private float healthIndicatorScale;
    [SerializeField] private float healthIndicatorChangeSpeed = 0.5f;
    [SerializeField] GameObject hitIndicator;
    RectTransform hitIndicatorTransform;
    Image hitIndicatorImg;
    [SerializeField] [Range(1f, 10f)]float hitIndicatorSpeed = 2f;
    public enum DamageOrRegen{
        Damage,
        Regen
    }
    Dictionary<DamageOrRegen, Color> healthChangeTypeToColor = new Dictionary<DamageOrRegen, Color>(){
        {DamageOrRegen.Damage, new Color(204f/255f, 51f/255f, 51f/255f)},
        {DamageOrRegen.Regen, new Color(57f/255f, 255f/255f, 51f/255f)}
    };

    //Shooting
    [Space]
    [Header("Shooting")]
    [SerializeField]
    Button shootBtn;
    [SerializeField]
    GameObject loadingImgGO;
    bool isShootingOnTimeOut;
    float shootingDisabledFor = 1f;
    float shootingTimeOut = 0f;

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

    public void UpdateHealthBarStatus()
    {
        float health = ScriptReferences.instance.healthManager.health;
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
        hitIndicatorImg.color = healthChangeTypeToColor[healtChangeType];
        //The 1.25f value is value which is the size of the indicator which will be visible enough to the player
        while(hitIndicatorTransform.localScale.x > 1.25f)
        {
            float scale = Mathf.MoveTowards(hitIndicatorTransform.localScale.x, 1.25f, Time.deltaTime * hitIndicatorSpeed);
            hitIndicatorTransform.localScale = new Vector2(scale, scale);
            yield return null;
        }
        yield return new WaitForSeconds(0.1f);
        //The 1.75f value is value which is the size of the indicator which will not be visible enough to the player
        while(hitIndicatorTransform.localScale.x < 1.75)
        {
            float scale = Mathf.MoveTowards(hitIndicatorTransform.localScale.x, 1.75f, Time.deltaTime * hitIndicatorSpeed);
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
        isShootingOnTimeOut = true;
        shootBtn.enabled = false;
        loadingImgGO.GetComponent<RectTransform>().localScale = Vector2.zero;

        AudioManager.instance.PlaySound("shoot");
    }

    public void OnShootButtonPressed()
    {
        TouchControl.buttonPressed = true;
    }
    public void OnShootButtonUnpressed()
    {
        TouchControl.buttonPressed = false;
    }

    void ShootingTimeOut()
    {
        if(!isShootingOnTimeOut) return;
        //Once the time elapse
        if(shootingTimeOut >= shootingDisabledFor)
        {
            isShootingOnTimeOut = false;
            shootBtn.enabled = true;
            shootingTimeOut = 0f;
            return;
        }
        float size = Mathf.Lerp(0, 1, shootingTimeOut/shootingDisabledFor);
        loadingImgGO.GetComponent<RectTransform>().localScale = new Vector2(size, size);
        shootingTimeOut += Time.deltaTime;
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