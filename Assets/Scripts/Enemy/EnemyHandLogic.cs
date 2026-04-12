using UnityEngine;

public class EnemyHandLogic : MonoBehaviour
{
     GameObject player;
     EnemyLogic logic;
     
    [Range(5f, 20f)] [SerializeField] float projectileSpeed = 10f;
    [Range(5f, 20f)] [SerializeField] float projectileSpeedAtSpecialAttacks;
    [SerializeField] GameObject projectileSpawnPoint;
    
    ProjectilePool projectilePool;
    ParticlePool particlePool;
    HealthManager healthManager;

    float angle;

    Vector2 direction;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        logic = GetComponentInParent<EnemyLogic>();
    }

    public void Initialize(ProjectilePool projectilePool, ParticlePool particlePool, HealthManager healthManager)
    {
        this.projectilePool = projectilePool;
        this.particlePool = particlePool;
        this.healthManager = healthManager;

        if(this.projectilePool == null || this.particlePool == null || this.healthManager == null)
        {
            Debug.LogWarning("The projectile pool variable wasn't set, deactivating this enemy!");
            gameObject.transform.parent.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        direction = player.transform.position - transform.position;
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 180f;

        //Prevents the hand from rotating if the enemy is idling
        if(logic.GetState() == EnemyLogic.State.Idle) return;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void SpawnProjectile(int projectileDamage = 1 ,bool isSpecialAttack = false ,Vector3? position = null, float zRotation = 0)
    {
        //Create projectile game object in game and initializes it's dependencies
        ProjectilePool.Sender sender = ProjectilePool.Sender.Enemy;
        GameObject proj = projectilePool.SpawnProjectile(sender, projectileDamage);
        
        proj.GetComponent<ProjectileLogic>().Initialize(projectilePool, particlePool, healthManager);
        Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>();
        
        //When the attack is summoned in the shoot phase of enemy
        if (!isSpecialAttack)
        {
            
            //Initializing the projectile's and hand's position and rotation
            transform.rotation = Quaternion.Euler(0, 0, angle);
            proj.transform.SetPositionAndRotation(projectileSpawnPoint.transform.position, Quaternion.Euler(0, 0, angle));

            //Apply velocity in the direction of player
            projRb.linearVelocity = direction * projectileSpeed;
            return;
        }
        if (position == null && zRotation == 0)
        {
            Debug.LogAssertion("Couldn't spawn projectiles on special attack, because position and rotation weren't assigned!");
            return;
        }
        proj.transform.SetPositionAndRotation(position.Value, Quaternion.Euler(0, 0, zRotation));
        projRb.linearVelocity = projectileSpeedAtSpecialAttacks * proj.transform.right.normalized;
    }
}
