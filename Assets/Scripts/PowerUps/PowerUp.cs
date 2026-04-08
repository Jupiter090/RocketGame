using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class PowerUp : MonoBehaviour
{
    int amount;
    List<GameObject> points = new List<GameObject>();
    int amountOfActivePoints;

    public abstract void ApplyPowerUp();

    public void RemovePoint(GameObject point, PowerUpsSpawner spawner)
    {
        //Deactivates the power up
        point.SetActive(false);
        amountOfActivePoints--;

        if(amountOfActivePoints == 0)
        {
            spawner.SpawnPowerUp(gameObject, amount, PowerUpsSpawner.RADIUS_FOR_POWER_UPS_SPAWNING, PowerUpsSpawner.RADIUS_FOR_POWER_UPS_SPAWNING);
        }
    }
    public List<GameObject> GetPowerUps()
    {
        return points;
    }

    public void AddPowerUp(GameObject powerUp)
    {
        points.Add(powerUp);
    }

    public void SetAmountToSpawn(int amount)
    {
        this.amount = amount;
    }
    public int GetAmountToSpawn()
    {
        return amount;
    }
    public void SetAmountOfActivePowerUps(int amount)
    {
        if(amount < 0 ) return;
        amountOfActivePoints = amount;
    }

    public void ResetPowerUpsList()
    {
        points = new List<GameObject>();
    }
}