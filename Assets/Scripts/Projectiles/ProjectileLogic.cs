using Unity.VisualScripting;
using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{
    float time = 0f;

    [SerializeField] GameObject projectileHitParticle;
    ProjectilePool projectilePool;
    ParticlePool particlePool;

    [HideInInspector] public Vector2 direction;
    private GameObject player;

    [SerializeField] [Range(1f, 20f)] int projectileDamage = 1;
    [SerializeField] ProjectilePool.Sender sender;

    [SerializeField] HealthManager healthManager;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        direction = player.transform.position - transform.position;

        if(projectilePool == null || particlePool == null)
        {
            Debug.LogWarning("The pool variables weren't set, deleting this projectile!");
            Destroy(gameObject);
        }
    }

    public void Initialize(ProjectilePool projectilePool, ParticlePool particlePool)
    {
        this.projectilePool = projectilePool;
        this.particlePool = particlePool;
        time = 0f;
    }

    void Update()
    {
        CountdownToDeletion();
    }

    public void CountdownToDeletion()
    {
        //Let's the projectile exist only for 5 seconds
        if(time < 5f)
        {
           time += Time.deltaTime;
           return;
        }
        projectilePool.DespawnProjectile(gameObject, sender);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        bool isPlayer = collision.CompareTag("Player");
        bool isEnemy = collision.CompareTag("Enemy");

        if(!isPlayer && !isEnemy) return;

        //Init of particle system
        GameObject ps = particlePool.SpawnParticle(projectileHitParticle);
        ps.transform.SetPositionAndRotation(transform.position, ps.transform.rotation * Quaternion.Euler(0f, 180f, 0f));

        AudioManager.instance.PlaySound("hit");
        StartCoroutine(particlePool.CountdownToDespawnParticle(ps, 2f));
        projectilePool.DespawnProjectile(gameObject, sender);

        if(isPlayer)
        {
            ps.transform.LookAt(player.transform.position);
            healthManager.TakeDamage(projectileDamage);
        }
        else if (isEnemy)
        {
            ps.transform.LookAt(collision.transform.position);
            collision.gameObject.GetComponent<EnemyHealthManager>().TakeDamage(projectileDamage);
        }
    }

    public void SetProjectileDamage(int damage)
    {
        projectileDamage = damage;
    }
}
