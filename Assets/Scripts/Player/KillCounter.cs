using System;
using UnityEngine;

public class KillCounter : MonoBehaviour
{


    int killCount = 0;

    void OnEnable()
    {
        EnemyHealthManager.enemyKilled += AddToCount;
    }
    void OnDisable()
    {
        EnemyHealthManager.enemyKilled -= AddToCount;
    }

    void AddToCount()
    {
        killCount++;
    }

    public int GetAmountOfKills()
    {
        return killCount;
    }
}