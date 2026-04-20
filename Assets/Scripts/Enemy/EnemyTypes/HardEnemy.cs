using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HardEnemy : EnemyLogic
{
    [SerializeField] [Range(1, 100)] int chanceOfSpecialAttack = 10;
    [SerializeField] GameObject specialAttackParticles;
    
    const float DISTANCE_TO_SPAWN_PROJECTILE_FROM_ENEMY = 1.5f;
    const int AMOUNT_OF_PROJECTILES_TO_SPAWN = 4;
    const int COOLDOWN_AFTER_SPECIAL_ATTACK = 10;
    const int PROJECTILE_DAMAGE_ON_SPECIAL_ATTACK = 3;

    Coroutine chargeSpecialAttack;

    bool isSpecialAttackOnCooldown = false;

    readonly Dictionary<float, Vector2> rotationToVector = new Dictionary<float, Vector2>()
    {
        {0f, Vector2.right},
        {90f, Vector2.up},
        {180f, Vector2.left},
        {270f, Vector2.down}
    };

    protected override void OnChaseState()
    {
        base.OnChaseState();
        CancelInvoke(nameof(Shoot));
        CancelInvoke(nameof(TryForSpecialAttack));
    }

    #region Shoot
    
    protected override void OnShootState()
    {
        base.OnShootState();
        if (isShootStateOnCooldown) return;
        CancelInvoke(nameof(Shoot));
        InvokeRepeating(nameof(Shoot), 0, cooldownOnShooting);
        
        CancelInvoke(nameof(TryForSpecialAttack));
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

    #region SpecialAttack
    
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
        //Immersion for player, plays sound, animation and spawns in particles
        AudioManager.instance.PlaySound("enemySpecialAttack");
        animationManager.PlayAnimation("chargeAnimation");
        cameraController.ShakeCameraEffect(0.25f, 0.25f);
        
        GameObject particles = particlePool.SpawnParticle(specialAttackParticles);
        particles.transform.position = transform.position;
        particlePool.DespawnParticle(particles, 5f);
        
        //Waits until the animation is finished only afterward the special attack is used
        yield return new WaitForSeconds(animationManager.GetTimeOfAnimation("chargeAnimation"));
        SpecialAttack();
    }

    void SpecialAttack()
    {
        float rotation = 0;
        
        for (int i = 0; i < AMOUNT_OF_PROJECTILES_TO_SPAWN; i++)
        {
            Vector2 position = (Vector2)transform.position + rotationToVector[rotation] * DISTANCE_TO_SPAWN_PROJECTILE_FROM_ENEMY;
            handLogic.SpawnProjectile(PROJECTILE_DAMAGE_ON_SPECIAL_ATTACK ,true, position, rotation);
            rotation += 90f;
        }
        StartCoroutine(CooldownAfterSpecialAttack());

        if(!isShootStateOnCooldown) OnShootState();
        else OnChaseState();
    }
    
    #endregion
}