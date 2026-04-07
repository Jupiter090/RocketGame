using System.Collections;
using UnityEngine;

public class PlayerHealthBarUI : MonoBehaviour
{
    [SerializeField] HealthManager healthManager;
    [SerializeField] GameObject healthIndicator;
    RectTransform healthIndicatorTransform;
    [SerializeField] GameObject healthPanel;
    float healthIndicatorScale;
    const float HEALTH_INDICATOR_CHANGE_SPEED = 0.5f;

    float maxHealth;
    float health;

    void Start()
    {
        healthIndicatorTransform = healthIndicator.GetComponent<RectTransform>();
    }

    public void UpdateHealthBarStatus()
    {
        health = healthManager.GetHealth();
        maxHealth = healthManager.GetMaxHealth();
        healthPanel.SetActive(health != maxHealth);
        
        healthIndicatorScale = health / maxHealth;
        StartCoroutine(ChangeHealthIndicatorSize());
    }

    IEnumerator ChangeHealthIndicatorSize()
    {
        while(healthIndicatorTransform.localScale.y != healthIndicatorScale)
        {
            float nextY = Mathf.MoveTowards(healthIndicatorTransform.localScale.y, healthIndicatorScale, Time.deltaTime * HEALTH_INDICATOR_CHANGE_SPEED);
            healthIndicatorTransform.localScale = new Vector3(healthIndicatorTransform.localScale.x, nextY, healthIndicatorTransform.localScale.z);

            yield return null;
        }
    }
}