using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(PowerUp))]
public class EffectCollision : MonoBehaviour
{
    [SerializeField] GameObject pointPoofGO;

    PowerUp powerUp;
    ParticlePool pool;
    PowerUpsSpawner powerUpsSpawner;

    const float DELAY_FOR_PARTICLES_DESPAWN = 2f;

    void Start()
    {
        powerUp = GetComponent<PowerUp>();
        if(pool == null)
        {
            Debug.LogWarning("This power up point doesn't have particle pool assigned, deleting this power up point!");
            Destroy(gameObject);
        }
    }

    public void Initialize(ParticlePool particlePool, PowerUpsSpawner powerUpsSpawner)
    {
        pool = particlePool;
        this.powerUpsSpawner = powerUpsSpawner;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //If the point is touched like player's projectile it will not count as collected
        if(!collision.gameObject.CompareTag("Player")) return;

        //Plays 'poof' particles
        GameObject particles = pool.SpawnParticle(pointPoofGO);
        particles.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
        pool.DespawnParticle(particles, DELAY_FOR_PARTICLES_DESPAWN);

        powerUp.ApplyPowerUp();
        
        powerUpsSpawner.RemovePowerUp(gameObject, powerUp);
        
        AudioManager.instance.PlaySound("effectPickUp");
    }
}
