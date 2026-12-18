using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossEnemy : EnemyLogic
{
    [Header("Minions")]
    [SerializeField] List<BossMinionEnemyInfo> minions;
    [SerializeField] float speedOfEnemyRotation = 1f;

    [Header("Special Attacks")]
    [SerializeField] [Range(1, 100)] int chanceOfSpecialAttack = 20;
    bool isSpecialAttackOnCooldown = false;
    [SerializeField] GameObject specialAttackParticles;
    
    //Dependencies for minions
    TimerSystem timerSystem;
    ScoreLogic scoreLogic;
    
    const float DISTANCE_OF_MINIONS_FROM_ENEMY = 1.25f;
    const int AMOUNT_OF_SPECIAL_ATTACK_VARIANTS = 2;
    const int PROJECTILE_DAMAGE_ON_SPECIAL_ATTACK = 3;
    
    const int SPECIAL_ATTACK_VARIANT_ONE_NUMBER_OF_SHOTS = 16;
    const float SPECIAL_ATTACK_VARIANT_ONE_TIME_BETWEEN_PROJECTILES = 0.1f;
    
    const float COOLDOWN_AFTER_SPECIAL_ATTACK = 10f;
    Coroutine chargeSpecialAttack;

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        RotateMinions();
    }

    void RotateMinions()
    {
        //Rotates the minions around the boss enemy
        foreach(BossMinionEnemyInfo minion in minions)
        {
            float angle = minion.angle;
            
            float x = Mathf.Cos(angle * Mathf.Deg2Rad);
            float y = Mathf.Sin(angle * Mathf.Deg2Rad);
            
            minion.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            minion.transform.position =  transform.position + DISTANCE_OF_MINIONS_FROM_ENEMY * new Vector3(x, y, 0);

            minion.angle += speedOfEnemyRotation;
            if (minion.angle >= 360) minion.angle -= 360f;
        }
    }

    public void SetDependencies(TimerSystem timerSystem, ScoreLogic scoreLogic)
    {
        this.timerSystem = timerSystem;
        this.scoreLogic = scoreLogic;

        if (scoreLogic == null || timerSystem == null)
        {
            Debug.LogAssertion("The dependencies for minion in the boss enemy class weren't set! \n" + "Disabling this enemy!");
            gameObject.SetActive(false);
        }
    }

    #region Chase State
    protected override void OnChaseState()
    {
        base.OnChaseState();
        CancelInvoke(nameof(Shoot));
        CancelInvoke(nameof(TryForSpecialAttack));
    }
    #endregion

    #region ShootState
    protected override void OnShootState()
    {
        base.OnShootState();
        CancelInvoke(nameof(Shoot));
        CancelInvoke(nameof(TryForSpecialAttack));
        
        InvokeRepeating(nameof(Shoot), 0f, cooldownOnShooting);
        InvokeRepeating(nameof(TryForSpecialAttack), 0, COOLDOWN_AFTER_SPECIAL_ATTACK);
    }

    void TryForSpecialAttack()
    {
        float chance = Random.value;
        if (chance > chanceOfSpecialAttack / 100 || isSpecialAttackOnCooldown)
        {
            return;
        }
        OnSpecialAttack();
    }

    IEnumerator CooldownAfterSpecialAttack()
    {
        isSpecialAttackOnCooldown = true;
        yield return new WaitForSeconds(COOLDOWN_AFTER_SPECIAL_ATTACK);
        isSpecialAttackOnCooldown = false;
    }
    
    #endregion
    
    #region SpecialAttacks
    protected override void OnSpecialAttack()
    {
        base.OnSpecialAttack();
        CancelInvoke(nameof(Shoot));
        CancelInvoke(nameof(TryForSpecialAttack));
        if(chargeSpecialAttack != null) StopCoroutine(chargeSpecialAttack);
        chargeSpecialAttack = StartCoroutine(ChargeSpecialAttack());
    }

    IEnumerator ChargeSpecialAttack()
    {
        AudioManager.instance.PlaySound("enemySpecialAttack");
        animationManager.PlayAnimation("chargeAnimation");
        cameraController.ShakeCameraEffect(0.25f, 0.25f);
        
        GameObject particles = particlePool.SpawnParticle(specialAttackParticles);
        particles.transform.position = transform.position;
        particlePool.DespawnParticle(particles, 3f);

        yield return new WaitForSeconds(animationManager.GetTimeOfAnimation("chargeAnimation"));
        
        if(minions.Count==0 || Random.Range(1, AMOUNT_OF_SPECIAL_ATTACK_VARIANTS + 1) == 1)
        {
            StartCoroutine(SpecialAttackVariant1());
            yield break;
        }
        
        SpecialAttackVariant2(); 
    }

    IEnumerator SpecialAttackVariant1()
    {
        float angleDifference = 360 / SPECIAL_ATTACK_VARIANT_ONE_NUMBER_OF_SHOTS;

        //Spawns in projectiles gradually in a circle around the enemy
        for (int i = 0; i < SPECIAL_ATTACK_VARIANT_ONE_NUMBER_OF_SHOTS; i++)
        {
            float angle = i * angleDifference;
            handLogic.SetRotationOfHand(0, 0, angle);
            handLogic.SpawnProjectile(PROJECTILE_DAMAGE_ON_SPECIAL_ATTACK, true, handLogic.GetProjectileSpawnPointPos(), angle + 180f);

            yield return new WaitForSeconds(SPECIAL_ATTACK_VARIANT_ONE_TIME_BETWEEN_PROJECTILES);
        }

        StartCoroutine(CooldownAfterSpecialAttack());
        if(!isShootStateOnCooldown) OnShootState();
        else OnChaseState();
    }
    void SpecialAttackVariant2()
    {
        //Chooses one of the minions to be freed
        int index = Random.Range(0, minions.Count);
        
        BossMinionEnemyInfo minionInfo = minions[index];
        minionInfo.EnableMinion(particlePool, handLogic.GetProjectilePool(), player, cameraController, scoreLogic, timerSystem, enemyManager);
        
        minions.RemoveAt(index);
        
        StartCoroutine(CooldownAfterSpecialAttack());
        if(!isShootStateOnCooldown) OnShootState();
        else OnChaseState();
    }
    #endregion
}
