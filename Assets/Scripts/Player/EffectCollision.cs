using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(PowerUp))]
public class EffectCollision : MonoBehaviour
{
    [SerializeField] GameObject ponitPoofGO;

    PowerUp powerUp;
    ParticlePool pool;

    void Start()
    {
        powerUp = GetComponent<PowerUp>();
        if(pool == null)
        {
            Debug.LogWarning("This power up point doesn't have particle pool assigned, deleting this power up point!");
            Destroy(gameObject);
        }
    }

    public void Initialize(ParticlePool particlePool)
    {
        pool = particlePool;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //If the point is touched like player's projectile it will not count as collected
        if(!collision.gameObject.CompareTag("Player")) return;

        //Plays 'poof' particles
        GameObject particles = pool.SpawnParticle(ponitPoofGO);
        particles.transform.position = new Vector3(transform.position.x, transform.position.y, -10);

        powerUp.ApplyPowerUp();
        
        ScriptReferences.instance.pointSpawner.RemovePowerUp(gameObject, powerUp);
        
        AudioManager.instance.PlaySound("effectPickUp");
        StartCoroutine(pool.DespawnParticle(particles, 2f));
        Destroy(gameObject);
    }
}
