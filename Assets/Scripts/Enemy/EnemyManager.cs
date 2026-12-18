using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    List<GameObject> activeEnemies = new List<GameObject>();
    float smallestDistance = 0;
    GameObject closestEnemy = null;
    
    
    [SerializeField] GameObject player;

    void Start()
    {
        InvokeRepeating(nameof(GetNearestEnemy), 0.05f, 0.05f);
    }

    public void AddEnemyToActiveList(GameObject enemy)
    {
        if (activeEnemies.Contains(enemy)) return;
        
        activeEnemies.Add(enemy);
    }
    public void RemoveEnemyFromActiveList(GameObject enemy)
    {
        if (!activeEnemies.Contains(enemy)) return;
        activeEnemies.Remove(enemy);
    }
    public GameObject GetClosestEnemy()
    {
        return closestEnemy;
    }

    void GetNearestEnemy()
    {
        if (activeEnemies.Count == 0) return;
        
        foreach(GameObject activeEnemy in activeEnemies)
        {
            if (smallestDistance == 0 && closestEnemy == null)
            {
                smallestDistance = (activeEnemy.transform.position - player.transform.position).sqrMagnitude;
                closestEnemy = activeEnemy;
                InvokeRepeating(nameof(UpdateDistanceToClosestEnemy), 0.05f, 0.05f);
                continue;
            }
            float distance = (activeEnemy.transform.position - player.transform.position).sqrMagnitude;
            if (distance >= smallestDistance) continue;

            smallestDistance = distance;
            closestEnemy = activeEnemy;
        }
    }

    void UpdateDistanceToClosestEnemy()
    {
        smallestDistance = (closestEnemy.transform.position - player.transform.position).sqrMagnitude;
    }
}