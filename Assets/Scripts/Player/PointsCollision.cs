using UnityEngine;

public class PointsCollision : MonoBehaviour
{
    [SerializeField] GameObject pointPoofGO;
    ParticlePool pool;
    ScoreLogic scoreLogic;

    public static float plusTime = 5f;
    const float DELAY_FOR_PARTICLES_DESPAWN = 2f;

    public void Initialize(ParticlePool particlePool, ScoreLogic scoreLogic)
    {
        pool = particlePool;
        this.scoreLogic = scoreLogic;
    }

    void Start()
    {
        if(pool == null)
        {
            Debug.LogWarning("This point doesn't have particle pool assigned, deleting this point!");
            Destroy(gameObject);
        }       
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //If the point is touched like player's projectile it will not count as collected
        if(!collision.gameObject.CompareTag("Player")) return;
        //Adds score
        scoreLogic.AddScore(1);

        //Plays 'poof' particles
        GameObject GO = pool.SpawnParticle(pointPoofGO);
        GO.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
        pool.DespawnParticle(GO, DELAY_FOR_PARTICLES_DESPAWN);

        ScriptReferences.instance.pointSpawner.RemovePoint(gameObject);

        //Adds time to player
        ScriptReferences.instance.timerSystem.AddTime(plusTime, true);

        //Plays sound
        AudioManager.instance.PlaySound("positive1");   
    }
}