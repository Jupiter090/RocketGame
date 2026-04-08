using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{   
    //Tiers of enemy
    public enum EnemyTiers
    {
        Tier1,
        Tier2,
        Tier3
    }
    [SerializeField] [Range(0f, 1f)] float chanceOfT1EnemySpawning = 0.1f;
    [SerializeField] [Range(0f, 1f)] float chanceOfT2EnemySpawning = 0.0f;
    [SerializeField] [Range(0f, 1f)] float chanceOfT3EnemySpawning = 0.0f;
    public List<EnemyLogic> enemyPrefabs;
    Dictionary<EnemyTiers, float> tierToChance;

    GameObject player;
    [SerializeField] ProjectilePool projectilePool;
    [SerializeField] ParticlePool particlePool;
    [SerializeField] ScoreLogic scoreLogic;
    [SerializeField] CameraController cameraController;
    [SerializeField] TimerSystem timerSystem;

    void Awake()
    {
        tierToChance = new Dictionary<EnemyTiers, float>
        {
            {EnemyTiers.Tier1, chanceOfT1EnemySpawning},
            {EnemyTiers.Tier2, chanceOfT2EnemySpawning},
            {EnemyTiers.Tier3, chanceOfT3EnemySpawning}
        };
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void SpawnEnemy(EnemyTiers tier, Vector2 pos)
    {
        //Chooses all of the enemies which have the desired tier and stores them in a list
        List<EnemyLogic> tierEnemies = enemyPrefabs.FindAll(enemy => enemy.tier == tier);
        //Chooses on of the enemies which have the desired tier
        EnemyLogic logic = tierEnemies[Random.Range(0, tierEnemies.Count)];

        //If the enemy tries to spawn so the player is already in it's viewing distance it will not spawn
        if(Vector2.Distance(player.transform.position, pos) <= logic.viewDistance) return;

        //Initializes the enemy and it's variables
        GameObject enemy = Instantiate(logic.gameObject);
        enemy.transform.position = pos;

        EnemyHealthManager enemyHealth = enemy.GetComponent<EnemyHealthManager>();
        EnemyHandLogic handLogic = enemy.GetComponentInChildren<EnemyHandLogic>();
        enemyHealth.Initialize(particlePool, scoreLogic, cameraController, timerSystem);
        handLogic.Initialize(projectilePool, particlePool);
    }
    public void TryToSpawnEnemy(EnemyTiers tier, Vector2 pos)
    {
        if(Random.value > tierToChance[tier]) return;
        SpawnEnemy(tier, pos);
    }
}