using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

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
    [FormerlySerializedAs("dieParticleSystemGO")] [SerializeField] GameObject dieParticleSystemGo;

    [Space]
    [Header("Rewards")]
    [SerializeField] [Range(1, 30)] int currencyForKilling;
    [SerializeField] [Range(1, 30)] int timeForKilling;

    [Space]
    [Header("Misc")]
    ParticlePool particlePool;
    ScoreLogic scoreLogic;
    CameraController cameraController;
    TimerSystem timerSystem;
    EnemyManager enemyManager;
    Material mat;


    const float DELAY_ON_PARTICLE_DESPAWN = 2f;
    
    public static event Action enemyKilled;

    void Start()
    {
        health = maxHealth;
        mat = GetComponent<SpriteRenderer>().material;
    }

    public void Initialize(ParticlePool particlePool, ScoreLogic scoreLogic, CameraController cameraController, TimerSystem timerSystem, EnemyManager enemyManager)
    {
        this.particlePool = particlePool;
        this.scoreLogic = scoreLogic;
        this.cameraController = cameraController;
        this.timerSystem = timerSystem;
        this.enemyManager = enemyManager;
    }

    public void TakeDamage(float amount)
    {
        health-=amount;
        healthBar.SetActive(true);

        //Updates health bar
        StartCoroutine(UpdateHealthBarSize());
        //Show red pulse on the enemy when it's hit
        StartCoroutine(ShowHitEffect());

        //If the enemy dies
        if(health > 0) return;
        //Effects & sounds
        cameraController.ShakeCameraEffect(0.25f, 0.25f);
        GameObject particleSys = particlePool.SpawnParticle(dieParticleSystemGo);
        particleSys.transform.position = transform.position;
        AudioManager.instance.PlaySound("enemyDie");
        
        enemyManager.RemoveEnemyFromActiveList(gameObject);

        Destroy(gameObject);
        particlePool.DespawnParticle(particleSys, DELAY_ON_PARTICLE_DESPAWN);

        scoreLogic.AddScore(currencyForKilling);
        enemyKilled.Invoke();
        timerSystem.AddTime(timeForKilling, true);
    }

    IEnumerator UpdateHealthBarSize()
    {
        while (healthIndicator.localScale.x != health/maxHealth)
        {
            float sizeX = Mathf.MoveTowards(healthIndicator.localScale.x, health/maxHealth, Time.deltaTime * healthBarDecreasmentSpeed);
            healthIndicator.localScale = new Vector2(sizeX, healthIndicator.localScale.y);
            yield return null;
        }
    }

    IEnumerator ShowHitEffect()
    {
        mat.SetFloat("_showEffect", 1f);
        mat.SetFloat("_pulseEffectTime", Time.time);

        yield return new WaitForSeconds(mat.GetFloat("_pulseDuration"));
        
        mat.SetFloat("_showEffect", 0f);
    }
}
