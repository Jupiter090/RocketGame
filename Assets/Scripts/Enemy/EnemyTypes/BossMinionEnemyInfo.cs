using UnityEngine;
using UnityEngine.Serialization;

public class BossMinionEnemyInfo : MonoBehaviour
{
    public float angle = 0f;
    public GameObject separationParticles;
    public GameObject hand;

    public void EnableMinion(ParticlePool particlePool, ProjectilePool projectilePool, GameObject player, CameraController cameraController, ScoreLogic scoreLogic, TimerSystem timerSystem, EnemyManager enemyManager)
    {
        //Enemy AI
        EasyEnemy minionLogic = GetComponent<EasyEnemy>();
        minionLogic.enabled = true;
        minionLogic.Initialize(particlePool, player, cameraController, enemyManager);
        
        //Enemy shooting AI
        hand.SetActive(true);
        EnemyHandLogic minionHandLogic = GetComponentInChildren<EnemyHandLogic>();
        minionHandLogic.Initialize(projectilePool, particlePool, player.GetComponent<HealthManager>());
        
        //Enemy health
        EnemyHealthManager health = GetComponent<EnemyHealthManager>();
        health.enabled = true;
        health.Initialize(particlePool, scoreLogic, cameraController, timerSystem, enemyManager);
        
        //Disables the particle effect and plays the separation particle effect
        ParticleSystem moveParticles = GetComponentInChildren<ParticleSystem>();
        moveParticles.gameObject.SetActive(false);
        GameObject particles = particlePool.SpawnParticle(separationParticles);
        particles.transform.position = transform.position;
        particlePool.DespawnParticle(particles, 2f);
        
        //Components dependencies
        transform.SetParent(null);
        GetComponent<Rigidbody2D>().simulated = true;
        GetComponent<AnimationManager>().enabled = true;
    }
}