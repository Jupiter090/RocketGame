using Unity.VisualScripting;
using UnityEngine;

public class ShootingLogic : MonoBehaviour
{
    [SerializeField] GameObject projectile;
    [SerializeField] ProjectilePool projectilePool;
    [SerializeField] ParticlePool particlePool;
    [SerializeField] [Range(5f, 20f)] float projectileSpeed;
    [SerializeField] EnemyManager enemyManager;

    [Range(1, 20)] public int projectileDamage = 1;
    [Range(0f, 1f)] [SerializeField] float aimAssistPercentage = 0f;
    GameObject projectileSpawnPoint;

    void Start()
    {
        projectileSpawnPoint = GameObject.FindGameObjectWithTag("ProjectileSpawnPoint");
        if(projectileSpawnPoint == null || projectilePool == null)
        {
            Debug.LogWarning("The object wasn't able initialize, missing variable references!");
            Destroy(this);
        }
    }

    public void Shoot()
    {
        //Create a projectile in the game world
        GameObject proj = projectilePool.SpawnProjectile(ProjectilePool.Sender.Player, projectileDamage);
        //Initialises the object
        ProjectileLogic logic = proj.GetComponent<ProjectileLogic>();
        logic.Initialize(projectilePool, particlePool);
        proj.transform.SetPositionAndRotation(projectileSpawnPoint.transform.position, Quaternion.Euler(0f, 0f, transform.eulerAngles.z - 90f));

        //Applies velocity to it based on where the player is looking
        Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();

        Vector2 direction = (Vector2)transform.up + GetDeltaAngle() * aimAssistPercentage;
        if (Vector2.Dot(transform.up, direction.normalized) <= 0)
        {
            direction = transform.up;
        }
        Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        projRB.gameObject.transform.rotation = rotation;
        
        projRB.linearVelocity = direction * projectileSpeed;
    }
    Vector2 GetDeltaAngle()
    {
        GameObject closestEnemy = enemyManager.GetClosestEnemy();
        if (closestEnemy == null) return Vector2.zero;
        Vector2 dir = closestEnemy.transform.position - projectileSpawnPoint.transform.position;
        
        return dir - (Vector2)transform.up;
    }

    public void SetAimAssistPercentage(float percentage)
    {
        if (percentage is < 0 or > 1) return;
        aimAssistPercentage = percentage;
    }
}
