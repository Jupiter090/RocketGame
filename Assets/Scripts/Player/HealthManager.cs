using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public float maxHealth = 100f;
    [HideInInspector] float health = 100f;

    [SerializeField] GameObject metalDieEffect;
    [SerializeField] ParticlePool pool;

    void Start()
    {
        health = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        ScriptReferences.instance.uiManager.UpdateHealthBarStatus();
        StartCoroutine(ScriptReferences.instance.uiManager.IndicateToPlayer(UIManager.DamageOrRegen.Damage));

        //Game over
        if(health > 0) return;
        gameObject.transform.GetChild(0).gameObject.SetActive(false);
        GameObject dieEffect = pool.SpawnParticle(metalDieEffect);
        dieEffect.transform.position = transform.position;
        StartCoroutine(pool.DespawnParticle(dieEffect, 2f));

        ScriptReferences.instance.uiManager.GameOver();
    }

    public void AddHealth(float amount)
    {
        //Makes sure that health doesn't surpass maxHealth
        health += health + amount <= maxHealth ? amount : maxHealth - health;
        ScriptReferences.instance.uiManager.UpdateHealthBarStatus();
        StartCoroutine(ScriptReferences.instance.uiManager.IndicateToPlayer(UIManager.DamageOrRegen.Regen));
    }

    public float GetHealth()
    {
        return health;
    }
}
