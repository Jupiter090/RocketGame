using UnityEngine;
using UnityEngine.Serialization;

public class PointsCollision : MonoBehaviour
{
    [FormerlySerializedAs("pointPoofGO")] [SerializeField] GameObject pointPoofGo;
    ParticlePool pool;
    ScoreLogic scoreLogic;
    PointsSpawner pointsSpawner;
    TimerSystem timerSystem;

    float addedTime = 5f;
    const float DELAY_FOR_PARTICLES_DESPAWN = 2f;

    public void Initialize(ParticlePool particlePool, ScoreLogic scoreLogic, PointsSpawner pointsSpawner, TimerSystem timerSystem, float addedTime)
    {
        pool = particlePool;
        this.scoreLogic = scoreLogic;
        this.pointsSpawner = pointsSpawner;
        this.timerSystem = timerSystem;
        this.addedTime = addedTime;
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
        GameObject GO = pool.SpawnParticle(pointPoofGo);
        GO.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
        pool.DespawnParticle(GO, DELAY_FOR_PARTICLES_DESPAWN);

       pointsSpawner.RemovePoint(gameObject);

        //Adds time to player
        timerSystem.AddTime(addedTime, true);

        //Plays sound
        AudioManager.instance.PlaySound("positive1");   
    }
}