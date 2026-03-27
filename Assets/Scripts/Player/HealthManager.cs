using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public float maxHealth = 100f;
    public float health = 100f;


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
        ScriptReferences.instance.uiManager.GameOver();
    }

    public void AddHealth(float amount)
    {
        //Makes sure that health doesn't surpass maxHealth
        health += health + amount <= maxHealth ? amount : maxHealth - health;
        ScriptReferences.instance.uiManager.UpdateHealthBarStatus();
        StartCoroutine(ScriptReferences.instance.uiManager.IndicateToPlayer(UIManager.DamageOrRegen.Regen));
    }
}
