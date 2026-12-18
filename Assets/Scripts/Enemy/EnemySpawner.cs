using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    [FormerlySerializedAs("chanceOfT1EnemySpawning")]
    [SerializeField] [Range(0f, 1f)] float chanceOfEnemySpawning = 0.1f;
    List<EnemyLogic> enemyPrefabs = new List<EnemyLogic>();

    [Header("Enemy prefabs")]
    [SerializeField] List<EnemyLogic> enemyObjects;
    
    [Space]

    [SerializeField] GameObject player;
    [SerializeField] ProjectilePool projectilePool;
    [SerializeField] ParticlePool particlePool;
    [SerializeField] ScoreLogic scoreLogic;
    [SerializeField] CameraController cameraController;
    [SerializeField] TimerSystem timerSystem;
    [SerializeField] HealthManager healthManager;
    [SerializeField] EnemyManager enemyManager;
    

    public GameObject SpawnEnemy(Vector2 pos, EnemyLogic enemyLogicChoice = null)
    {
        //Chooses on of the enemies which have the desired tier
        EnemyLogic logic = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];
        if (enemyLogicChoice != null) logic = enemyLogicChoice;

        //If the enemy tries to spawn so the player is already in it's viewing distance it will not spawn
        if(Vector2.Distance(player.transform.position, pos) <= logic.viewDistance) return null;

        //Initializes the enemy and it's variables
        GameObject enemy = Instantiate(logic.gameObject);
        enemy.transform.position = pos;

        EnemyHealthManager enemyHealth = enemy.GetComponent<EnemyHealthManager>();
        EnemyHandLogic handLogic = enemy.GetComponentInChildren<EnemyHandLogic>();
        EnemyLogic enemyLogic = enemy.GetComponent<EnemyLogic>();
        enemyLogic.Initialize(particlePool, player, cameraController, enemyManager);
        //Special case for boss enemy which has more dependencies
        if (enemyLogic is BossEnemy bossEnemy)
        {
            bossEnemy.SetDependencies(timerSystem, scoreLogic);
        }
        
        enemyHealth.Initialize(particlePool, scoreLogic, cameraController, timerSystem, enemyManager);
        handLogic.Initialize(projectilePool, particlePool, healthManager);

        return enemy;
    }
    public void TryToSpawnEnemy(Vector2 pos)
    {
        if(Random.value > chanceOfEnemySpawning) return;
        SpawnEnemy(pos);
    }

    public void AddEnemyToSpawnList(EnemyLogic enemy)
    {
        enemyPrefabs.Add(enemy);
    }

    void Awake()
    {
        enemyPrefabs.Add(enemyObjects[0]);
    }

    public List<EnemyLogic> GetEnemyObjectsList()
    {
        return enemyObjects;
    }
}