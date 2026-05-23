using System.Collections.Generic;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using Unity.VisualScripting;
using UnityEngine;

public class PointsSpawner : MonoBehaviour
{

    
    //Point prefabs
    [SerializeField] GameObject point;
    [SerializeField] GameObject player;
    
    //Just for organization in unity hierarchy
    [SerializeField] GameObject pointsEmpty;

    //List of every point
    readonly List<GameObject> points = new();
    int amountOfActivePoints;

    int pointsAmount;
    float addedTime = 0f;

    //Dependencies
    [SerializeField] EnemySpawner enemySpawner;
    [SerializeField] ParticlePool particlePool;
    [SerializeField] ScoreLogic scoreLogic;
    [SerializeField] ClosestPointLogic closestPointLogic;
    [SerializeField] PowerUpsSpawner powerUpsSpawner;
    [SerializeField] TimerSystem timerSystem;

    const int RADIUS_FOR_ENEMY_SPAWNING = 10;

    public void SpawnPoints(int amount, float rangeX = 100f, float rangeY = 100f)
    {
        for (int i = 0; i < amount; i++)
        {
            //Chooses the position of where the point should spawn in a range from the player
            float xPos = Random.Range(player.transform.position.x - rangeX, player.transform.position.x + rangeX);
            float yPos = Random.Range(player.transform.position.y - rangeY, player.transform.position.y + rangeY);

            //Spawns new points if the list was empty, or if the amount to spawn is more than the previous one
            if(points.Count == 0 || i > points.Count - 1)
            {
                GameObject pointGo = Instantiate(point);
                pointGo.transform.position = new Vector3(xPos, yPos);
                pointGo.transform.SetParent(pointsEmpty.transform);

                PointsCollision collision = pointGo.GetComponent<PointsCollision>();
                collision.Initialize(particlePool, scoreLogic, this, timerSystem, addedTime);

                points.Add(pointGo);
            }
            //Reactivates already spawned points
            else
            {
                points[i].SetActive(true);
                points[i].transform.position = new Vector3(xPos, yPos);
            }

            //Spawning of enemies in radius of 5 around the point, the chances of the enemy spawning are in the enemySpawner class
            Vector2 enemyPos = new Vector2(Random.Range(xPos + RADIUS_FOR_ENEMY_SPAWNING, xPos - RADIUS_FOR_ENEMY_SPAWNING), Random.Range(yPos + RADIUS_FOR_ENEMY_SPAWNING, yPos - RADIUS_FOR_ENEMY_SPAWNING));
            enemySpawner.TryToSpawnEnemy(enemyPos);
        }

        amountOfActivePoints = amount;
    }

    /// <summary>
    /// Spawns everything needed for the game to start
    /// </summary>
    public void SpawnAllPointsAndEffects()
    {
        SpawnPoints(pointsAmount);
        closestPointLogic.FindClosestPoint(points);
        powerUpsSpawner.SpawnAllPowerUps();
    }

    //Removes point from list and if all points were used, it spawns new ones
    public void RemovePoint(GameObject point)
    {
        //Deactivates the point
        points[points.IndexOf(point)].SetActive(false);
        amountOfActivePoints--;

        if (amountOfActivePoints == 0)
        {
            SpawnAllPointsAndEffects();
            return;
        }

        closestPointLogic.FindClosestPoint(points);
    }
    
    public List<GameObject> GetPoints()
    {
        return points;
    }

    public void SetAddedTime(float amount)
    {
        addedTime = amount;
    }
    public void SetPointsAmount(int amount)
    {
        pointsAmount = amount;
    }

    public GameObject SpawnPoint(Vector2 pos)
    {
        GameObject pointGo = Instantiate(point);
        pointGo.transform.position = new Vector3(pos.x, pos.y);
        pointGo.transform.SetParent(pointsEmpty.transform);

        PointsCollision collision = pointGo.GetComponent<PointsCollision>();
        collision.Initialize(particlePool, scoreLogic, this, timerSystem, addedTime);

        points.Add(pointGo);
        closestPointLogic.FindClosestPoint(points);
        return pointGo;
    }
}
