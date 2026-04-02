using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{
    float time = 0f;

    [SerializeField]
    GameObject projectileHitParticle;

    public Vector2 direction;
    private GameObject player;

    [SerializeField] [Range(1f, 20f)]
    int projectileDamage = 1;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        direction = player.transform.position - transform.position;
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
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //Init of particle system
        GameObject ps = Instantiate(projectileHitParticle);
        ps.transform.position = transform.position;;

        if(collision.gameObject.CompareTag("Player"))
        {
            ps.transform.LookAt(player.transform.position);
            ps.transform.rotation = ps.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
            ScriptReferences.instance.healthManager.TakeDamage(projectileDamage);
            AudioManager.instance.PlaySound("hit");
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            ps.transform.LookAt(collision.transform.position);
            ps.transform.rotation = ps.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
            collision.gameObject.GetComponent<EnemyLogic>().TakeDamage(projectileDamage);
            AudioManager.instance.PlaySound("hit");
        }
        else
        {
            return;
        }
        Destroy(gameObject);
        Destroy(ps, 1f);
    }

    public void SetProjectileDamage(int damage)
    {
        projectileDamage = damage;
    }
}
