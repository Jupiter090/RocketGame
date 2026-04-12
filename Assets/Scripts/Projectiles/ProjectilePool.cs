using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectilePool : MonoBehaviour
{
    [SerializeField] GameObject playerProjectilePrefab;
    [SerializeField] GameObject enemyProjectilePrefab;
    [Tooltip("This is the pool size for each particle individually")]
    [SerializeField] int poolSize;
    //Just for organisation in the scene hierarchy
    [SerializeField] GameObject projectilesEmptyGO;

    Queue<GameObject> enemyProjectilesQueue = new();
    Queue<GameObject> playerProjectilesQueue = new();
    Queue<GameObject> enemySpecialAttackProjectilesQueue = new();

    public enum Sender
    {
        Enemy,
        EnemySpecialAttack,
        Player
    }
    Dictionary<Sender, Queue<GameObject>> SenderToQueue = new();
    Dictionary<Sender, GameObject> SenderToPrefab = new();

    void Start()
    {
        //Converts sender type to the correct queue
        SenderToQueue.Add(Sender.Enemy, enemyProjectilesQueue);
        SenderToQueue.Add(Sender.Player, playerProjectilesQueue);

        //Converts sender type to the correct prefab
        SenderToPrefab.Add(Sender.Enemy, enemyProjectilePrefab);
        SenderToPrefab.Add(Sender.Player, playerProjectilePrefab);

        //Initialises both of the enemy and player queues
        InstantiateProjectilesToQueues(Sender.Enemy);
        InstantiateProjectilesToQueues(Sender.Player);
    }

    void InstantiateProjectilesToQueues(Sender sender)
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject proj = Instantiate(SenderToPrefab[sender]);
            proj.transform.SetParent(projectilesEmptyGO.transform);
            proj.SetActive(false);
            SenderToQueue[sender].Enqueue(proj);
        }
    }

    public GameObject SpawnProjectile(Sender sender, int projectileDamage)
    {
        if(SenderToQueue[sender].Count == 0)
        {
            Debug.LogWarning("The pool for projectiles has ran out!");
            return Instantiate(SenderToPrefab[sender]);
        }

        GameObject proj = SenderToQueue[sender].Dequeue();
        proj.SetActive(true);
        proj.GetComponent<ProjectileLogic>().SetProjectileDamage(projectileDamage);
        return proj;
    }

    public void DespawnProjectile(GameObject projectile, Sender sender)
    {
        projectile.SetActive(false);
        SenderToQueue[sender].Enqueue(projectile);
    }
}
