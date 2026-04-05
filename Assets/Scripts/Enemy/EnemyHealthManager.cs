using UnityEngine;

public class EnemyHealthManager : MonoBehaviour
{

    [Header("Enemy health")]
    [SerializeField]
    float maxHealth = 100;
    float health = 100;
    [SerializeField]
    GameObject healthBar;
    [SerializeField]
    RectTransform healthIndicator;
    [SerializeField] [Range(0.1f, 1f)]
    float healthBarDecreasmentSpeed = 0.5f;
    [SerializeField]
    GameObject dieParticleSystemGO;

    [Space]
    [Header("Rewards")]
    [SerializeField] [Range(1, 10)] int currencyForKilling;
    [SerializeField] [Range(1, 30)] int timeForKilling;

    [Space]
    [Header("Misc")]
    ParticlePool particlePool;

    void Start()
    {
        health = maxHealth;
    }

    public void Initialize(ParticlePool particlePool)
    {
        this.particlePool = particlePool;
    }

    void Update()
    {
        UpdateHealthBarSize();
    }

    public void TakeDamage(float amount)
    {
        health-=amount;
        healthBar.SetActive(true);
        if(health > 0) return;

        //If the enemy dies
        ScriptReferences.instance.cameraController.ShakeCameraEffect(0.25f, 0.25f);
        GameObject particleSys = particlePool.SpawnParticle(dieParticleSystemGO);
        particleSys.transform.position = transform.position;
        AudioManager.instance.PlaySound("enemyDie");

        Destroy(gameObject);
        StartCoroutine(particlePool.DespawnParticle(particleSys, 2f));
        ScriptReferences.instance.uiManager.AddScore(currencyForKilling);
        ScriptReferences.instance.timerSystem.AddTime(timeForKilling, true);
    }

    public void UpdateHealthBarSize()
    {
        float sizeX = Mathf.MoveTowards(healthIndicator.localScale.x, health/maxHealth, Time.deltaTime * healthBarDecreasmentSpeed);
        healthIndicator.localScale = new Vector2(sizeX, healthIndicator.localScale.y);
    }
}
