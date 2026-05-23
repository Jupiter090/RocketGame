using System.Collections.Generic;
using UnityEngine;

public class PowerUpsSpawner : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] GameObject powerUpsEmpty;

    [SerializeField] ParticlePool particlePool;
    [SerializeField] EnemySpawner enemySpawner;

    public List<PowerUp> powerUps;

    public const int RADIUS_FOR_POWER_UPS_SPAWNING = 150;
    const int RADIUS_FOR_ENEMY_SPAWNING = 10;

    public void SpawnPowerUp(GameObject powerUp, int amount, float rangeX, float rangeY)
    {
        //Adds the power up to it's corresponding list
        PowerUp pu = powerUp.GetComponent<PowerUp>();
        List<GameObject> powerUps = pu.GetPowerUps();
        pu.SetAmountOfActivePowerUps(amount);
        for (int i = 0; i < amount; i++)
        {
            //Chooses the position of where the power up should spawn in some kind of range from the player
            float xPos = Random.Range(player.transform.position.x - rangeX, player.transform.position.x + rangeX);
            float yPos = Random.Range(player.transform.position.y - rangeY, player.transform.position.y + rangeY);

            //Spawns new power ups if the list is empty, or if the amount is more than the previous amount
            if(powerUps.Count == 0 || i > powerUps.Count - 1)
            {
                GameObject powerUpGo = Instantiate(powerUp);
                powerUpGo.transform.position = new Vector3(xPos, yPos);
                powerUpGo.transform.SetParent(powerUpsEmpty.transform);

                EffectCollision collision = powerUpGo.GetComponent<EffectCollision>();
                collision.Initialize(particlePool, this);
                //Adds the power up to it's corresponding list
                pu.AddPowerUp(powerUpGo);
            }
            //Reactivates the power ups
            else
            {
                powerUps[i].SetActive(true);
                powerUps[i].transform.position = new Vector3(xPos, yPos);
            }

            //Spawning of enemies in radius of 10 around the point, the chances of the enemy spawning are in the enemySpawner class
            Vector2 enemyPos = new (Random.Range(xPos + RADIUS_FOR_ENEMY_SPAWNING, xPos + RADIUS_FOR_ENEMY_SPAWNING), Random.Range(yPos + RADIUS_FOR_ENEMY_SPAWNING, yPos + RADIUS_FOR_ENEMY_SPAWNING));
            enemySpawner.TryToSpawnEnemy(enemyPos);
        }
    }

    //Removes that power up from the list of all power ups
    public void RemovePowerUp(GameObject point, PowerUp powerUp)
    {
        PowerUp pu = powerUps.Find(PU => PU.GetType() == powerUp.GetType());
        pu.RemovePoint(point, this);
    }

    public void SpawnAllPowerUps()
    {
        foreach (PowerUp pu in powerUps)
        {
            pu.ResetPowerUpsList();
            SpawnPowerUp(pu.gameObject, pu.GetAmountToSpawn(), RADIUS_FOR_POWER_UPS_SPAWNING, RADIUS_FOR_POWER_UPS_SPAWNING);   
        }
    }

    public GameObject SpawnPowerUpAtPosition(GameObject powerUp, Vector2 pos)
    {
        //Adds the power up to it's corresponding list
        PowerUp pu = powerUp.GetComponent<PowerUp>();
        List<GameObject> powerUps = pu.GetPowerUps();
        pu.SetAmountOfActivePowerUps(2);
        
        GameObject powerUpGo = Instantiate(powerUp);
        powerUpGo.transform.position = pos;
        powerUpGo.transform.SetParent(powerUpsEmpty.transform);

        EffectCollision collision = powerUpGo.GetComponent<EffectCollision>();
        collision.Initialize(particlePool, this);
        //Adds the power up to it's corresponding list
        pu.AddPowerUp(powerUpGo);
        return powerUpGo;
    }
}