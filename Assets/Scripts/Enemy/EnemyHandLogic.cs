using UnityEngine;

public class EnemyHandLogic : MonoBehaviour
{
     GameObject player;
     EnemyLogic logic;

    [SerializeField] GameObject projectile;
    [Range(5f, 20f)] [SerializeField] float projectileSpeed = 10f;
    [SerializeField] GameObject projectileSpawnPoint;
    ProjectilePool projectilePool;
    ParticlePool particlePool;

    float angle;

    Vector2 direction;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        logic = GetComponentInParent<EnemyLogic>();
    }

    public void Initialize(ProjectilePool projectilePool, ParticlePool particlePool)
    {
        this.projectilePool = projectilePool;
        this.particlePool = particlePool;

        if(this.projectilePool == null || this.particlePool == null)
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

    public void SpawnProjectile()
    {
        GameObject proj = projectilePool.SpawnProjectile(ProjectilePool.Sender.Enemy);
        proj.GetComponent<ProjectileLogic>().Initialize(projectilePool, particlePool);

        //Initializing the projectile's and hand's position and rotation
        transform.rotation = Quaternion.Euler(0, 0, angle);
        proj.transform.SetPositionAndRotation(projectileSpawnPoint.transform.position, Quaternion.Euler(0, 0, angle));

        //Apply velocity in the direction of player
        Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();
        projRB.linearVelocity = direction * projectileSpeed;
    }
}
