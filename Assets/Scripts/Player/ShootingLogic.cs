using UnityEngine;

public class ShootingLogic : MonoBehaviour
{
    [SerializeField] GameObject projectile;
    [SerializeField] [Range(5f, 20f)] float projectileSpeed;

    [Range(1, 20)] public int projectileDamage = 1;
    GameObject projectileSpawnPoint;

    void Start()
    {
        projectileSpawnPoint = GameObject.FindGameObjectWithTag("ProjectileSpawnPoint");
        if(projectileSpawnPoint == null)
        {
            Debug.LogAssertion("The projectile spawn point object for the player wasn't found!");
            Destroy(this);
        }
    }

    public void Shoot()
    {
        //Create a projectile in the game world
        GameObject proj = Instantiate(projectile);
        proj.GetComponent<ProjectileLogic>().SetProjectileDamage(projectileDamage);
        proj.transform.SetPositionAndRotation(projectileSpawnPoint.transform.position, Quaternion.Euler(0f, 0f, transform.eulerAngles.z - 90f));

        //Applies velocity to it based on where the player is looking
        Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();
        Vector2 direction = transform.up;
        projRB.linearVelocity = direction * projectileSpeed;
    }
}
