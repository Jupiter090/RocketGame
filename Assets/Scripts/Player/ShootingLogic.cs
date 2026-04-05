using UnityEngine;

public class ShootingLogic : MonoBehaviour
{
    [SerializeField] GameObject projectile;
    [SerializeField] ProjectilePool projectilePool;
    [SerializeField] ParticlePool particlePool;
    [SerializeField] [Range(5f, 20f)] float projectileSpeed;

    [Range(1, 20)] public int projectileDamage = 1;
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
        GameObject proj = projectilePool.SpawnProjectile(ProjectilePool.Sender.Player);
        //Initialises the object
        ProjectileLogic logic = proj.GetComponent<ProjectileLogic>();
        logic.Initialize(projectilePool, particlePool);
        logic.SetProjectileDamage(projectileDamage);
        proj.transform.SetPositionAndRotation(projectileSpawnPoint.transform.position, Quaternion.Euler(0f, 0f, transform.eulerAngles.z - 90f));

        //Applies velocity to it based on where the player is looking
        Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();
        Vector2 direction = transform.up;
        projRB.linearVelocity = direction * projectileSpeed;
    }
}
