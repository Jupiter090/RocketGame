using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PointSpawner : MonoBehaviour
{

    
    //Point prefabs
    [SerializeField] GameObject point;
    GameObject player;
    
    public List<PowerUp> powerUps;

    //Just for organisation in unity hierarchy
    [SerializeField] GameObject pointsEmpty;
    [SerializeField] GameObject effectsEmpty;

    //List of every point
    public List<GameObject> points;

    public int pointsAmount;

    [SerializeField] EnemySpawner enemySpawner;
    [SerializeField] ParticlePool particlePool;
    [SerializeField] ScoreLogic scoreLogic;
    [SerializeField] ClosestPointLogic closestPointLogic;
    

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        points = new List<GameObject>();
    }

    #region  Spawning

    public void SpawnPoints(int amount, float rangeX = 100f, float rangeY = 100f)
    {
        for (int i = 0; i < amount; i++)
        {
            //Chooses the position of where the point should spawn in some kind of range from the player
            float xPos = Random.Range(player.transform.position.x - rangeX, player.transform.position.x + rangeX);
            float yPos = Random.Range(player.transform.position.y - rangeY, player.transform.position.y + rangeY);

            GameObject pointGO = Instantiate(point);
            pointGO.transform.position = new Vector3(xPos, yPos);
            pointGO.transform.SetParent(pointsEmpty.transform);

            PointsCollision collision = pointGO.GetComponent<PointsCollision>();
            collision.Initialize(particlePool, scoreLogic);

            points.Add(pointGO);
            
            //Spawning of enemies in radius of 5 around the point, the chances of the enemy spawning are in the enemySpawner class
            Vector2 enemyPos = new (Random.Range(xPos + 5, xPos - 5), Random.Range(yPos + 5, yPos - 5));
            enemySpawner.TryToSpawnEnemy(EnemySpawner.EnemyTiers.Tier1, enemyPos);
        }
    }

    /// <summary>
    /// Spawns power ups around players. These special points can give the player a variety of effects, power-ups or boosts.
    /// </summary>
    public void SpawnPowerUp(GameObject powerUp, int amount, float rangeX, float rangeY)
    {
        for (int i = 0; i < amount; i++)
        {
            //Chooses the position of where the power up should spawn in some kind of range from the player
            float xPos = Random.Range(player.transform.position.x - rangeX, player.transform.position.x + rangeX);
            float yPos = Random.Range(player.transform.position.y - rangeY, player.transform.position.y + rangeY);

            GameObject effectGO = Instantiate(powerUp);
            effectGO.transform.position = new Vector3(xPos, yPos);
            effectGO.transform.SetParent(effectsEmpty.transform);

            EffectCollision collision = effectGO.GetComponent<EffectCollision>();
            collision.Initialize(particlePool);

            //Adds the power up to it's coresponding list
            PowerUp pu = powerUp.GetComponent<PowerUp>();
            pu.points.Add(effectGO);

            //Spawning of enemies in radius of 5 around the point, the chances of the enemy spawning are in the enemySpawner class
            Vector2 enemyPos = new (Random.Range(xPos + 5, xPos + 5), Random.Range(yPos + 5, yPos + 5));
            enemySpawner.TryToSpawnEnemy(EnemySpawner.EnemyTiers.Tier1, enemyPos);
        }
    }

    /// <summary>
    /// Spawns everything need for the game to start
    /// </summary>
    public void SpawnEverything()
    {
        SpawnPoints(pointsAmount, 100, 100);
        closestPointLogic.FindClosestPoint(points);
        powerUps.ForEach(powerUp => SpawnPowerUp(powerUp.gameObject, powerUp.amount, 150, 150));
    }

    #endregion

    //Removes point from list and if all points were used, it spawn new ones
    public void RemovePoint(GameObject point)
    {
        points.Remove(point);

        if (points.Count == 0)
        {
            SpawnEverything();
        }

        closestPointLogic.FindClosestPoint(points);
    }
    

    //Removes that point from the list of all points with that power up
    public void RemovePowerUp(GameObject point, PowerUp powerUp)
    {
        PowerUp powerUp_ = powerUps.Find(PU => PU.GetType() == powerUp.GetType());
        powerUp_.RemovePoint(point);
        if(powerUp_.points.Count == 0) SpawnPowerUp(powerUp_.gameObject, powerUp_.amount, 150, 150);
    }
    

    public void FindAllPoints()
    {
        points = new List<GameObject>();
        GameObject[] p = GameObject.FindGameObjectsWithTag("Point");
        for (int i = 0; i < p.Length; i++)
        {
            points.Add(p[i]);
        }
    }
}
