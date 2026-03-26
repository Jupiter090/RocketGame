using UnityEngine;

public class EnemyHandLogic : MonoBehaviour
{
    private GameObject player;

    [SerializeField]
    private GameObject projectile;
    [Range(5f, 20f)] [SerializeField]
    private float projectileSpeed = 10f;
    [SerializeField]
    private GameObject projectileSpawnPoint;

    float angle;

    private Vector2 direction;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        direction = (Vector2)player.transform.position - (Vector2)transform.position;
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 180f;
        //Prevents the hand from rotating if player isn't in sight
        if(!transform.parent.GetComponent<EnemyLogic>().isPlayerInSight) return;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void SpawnProjectile()
    {
        GameObject proj = Instantiate(projectile);

        //Initializing the projectile's and hand's position and rotation
        transform.rotation = Quaternion.Euler(0, 0, angle);
        proj.transform.SetPositionAndRotation(projectileSpawnPoint.transform.position, Quaternion.Euler(0, 0, angle));

        //Apply velocity in the direction of player
        Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();
        projRB.linearVelocity = direction * projectileSpeed;
    }
}
