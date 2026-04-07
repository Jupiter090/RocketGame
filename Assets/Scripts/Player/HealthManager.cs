using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    [HideInInspector] float health = 100f;

    [SerializeField] GameObject metalDieEffect;
    [SerializeField] ParticlePool pool;
    [SerializeField] HitIndicatorUI hitIndicatorUI;

    [SerializeField] GameOverUI gameOverUI;
    [SerializeField] PlayerHealthBarUI healthBarUI;

    void Start()
    {
        health = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        healthBarUI.UpdateHealthBarStatus();
        StartCoroutine(hitIndicatorUI.IndicateToPlayer(HitIndicatorUI.DamageOrRegen.Damage));

        //Game over
        if(health > 0) return;
        gameObject.transform.GetChild(0).gameObject.SetActive(false);
        GameObject dieEffect = pool.SpawnParticle(metalDieEffect);
        dieEffect.transform.position = transform.position;
        StartCoroutine(pool.CountdownToDespawnParticle(dieEffect, 2f));

        gameOverUI.GameOver();
    }

    public void AddHealth(float amount)
    {
        //Makes sure that health doesn't surpass maxHealth
        health += health + amount <= maxHealth ? amount : maxHealth - health;
        healthBarUI.UpdateHealthBarStatus();
        StartCoroutine(hitIndicatorUI.IndicateToPlayer(HitIndicatorUI.DamageOrRegen.Regen));
    }

    public float GetHealth()
    {
        return health;
    }
    public float GetMaxHealth()
    {
        return maxHealth;
    }
    public void SetMaxHealth(float maxHealth)
    {
        this.maxHealth = maxHealth;
    }
}
