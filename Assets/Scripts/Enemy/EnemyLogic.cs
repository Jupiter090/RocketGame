using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] [RequireComponent(typeof(AnimationManager))]
public abstract class EnemyLogic : MonoBehaviour
{
    Rigidbody2D rb;
    protected GameObject player;
    protected AnimationManager animationManager;
    Vector2 direction;

    [Header("Movement")]
    [Range(1f, 10f)] [SerializeField] [Tooltip("Speed which the enemy is moving towards the player")]
    float movementSpeed = 1f;
    [Range(1f, 10f)] [SerializeField] [Tooltip("Speed which the enemy decelerates after the player is too close")]
    float decelerationSpeed = 3f;

    [Range(1f, 10f)] [SerializeField]
    float distanceToShootFrom = 1f;
    [Range(1f, 20f)] [SerializeField]
    public float viewDistance = 1f;

    [Header("Enemy's hand")]
    [SerializeField]
    GameObject hand;
    protected EnemyHandLogic handLogic;


    [Space]
    [Header("Enemy behavior")]
    [SerializeField] [Range(0.1f, 5f)] protected float cooldownOnShooting = 2f;
    [SerializeField] protected int amountOfIdleAnimations = 0;
    
    protected bool isShootStateOnCooldown = false;
    
    const int COOLDOWN_BETWEEN_IDLE_ANIMATIONS = 10;

    protected ParticlePool particlePool;
    protected CameraController cameraController;
    protected EnemyManager enemyManager;


    public enum State{Idle, Chase,Shoot, SpecialAttack}
    protected State currentState;
    
    void Start()
    {
        if (hand == null || particlePool == null || player == null || cameraController == null)
        {
            Destroy(gameObject);
            Debug.LogAssertion("The dependencies for enemy weren't assigned!");
        }

        //Gets needed variables attached to this object
        rb = GetComponent<Rigidbody2D>();
        animationManager = GetComponent<AnimationManager>();
        handLogic = GetComponentInChildren<EnemyHandLogic>();
        player = GameObject.FindGameObjectWithTag("Player");

        OnIdleState();
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Idle: UpdateIdleState(); break;
        }

    }
    protected virtual void FixedUpdate()
    {
        switch (currentState)
        {
            case State.Chase: FixedUpdateChaseState(); break;
            case State.Shoot: FixedUpdateShootState(); break;
            case State.SpecialAttack: FixedUpdateSpecialAttackState(); break;
        }
    }

    public void Initialize(ParticlePool particlePool, GameObject player, CameraController cameraController, EnemyManager enemyManager)
    {
        this.particlePool = particlePool;
        if(player.CompareTag("Player"))this.player = player;
        this.cameraController = cameraController;
        this.enemyManager = enemyManager;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cadetBlue;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
    }

    void OnEnable()
    {
        GameOver.OnPlayerDied += OnGameOver;
    }
    
    void OnDisable()
    {
        GameOver.OnPlayerDied -= OnGameOver;
    }

    public void OnGameOver()
    {
        enabled = false;
        GetComponentInChildren<EnemyHandLogic>().enabled = false;
    }

    public State GetState()
    {
        return currentState;
    }

    #region Idle state

    protected virtual void OnIdleState()
    {
        currentState = State.Idle;
        StartCoroutine(PlayIdleAnim());
    }
    void UpdateIdleState()
    {
        direction = player.transform.position - transform.position;
        
        //When the player is in sight
        if(direction.sqrMagnitude < (viewDistance*viewDistance))
        {
            OnChaseState();
        }
    }
    
    IEnumerator PlayIdleAnim()
    {
        if (amountOfIdleAnimations == 0) yield break;
        
        while (currentState == State.Idle)
        {
            int delay = UnityEngine.Random.Range(1, COOLDOWN_BETWEEN_IDLE_ANIMATIONS + 1);
            yield return new WaitForSeconds(delay);

            int version = UnityEngine.Random.Range(1, amountOfIdleAnimations + 1);
            animationManager.PlayAnimation("idleAnimation" + version);
        }
    }

    #endregion

    #region  Chase state

    protected virtual void OnChaseState()
    {
        currentState = State.Chase;
        enemyManager.AddEnemyToActiveList(gameObject);
    }

    void FixedUpdateChaseState()
    {
        direction = player.transform.position - transform.position;
        
        //If the player is in shooting distance to the enemy
        if (direction.sqrMagnitude > distanceToShootFrom * distanceToShootFrom)
        {
            rb.linearVelocity = direction.normalized * movementSpeed;
            return;
        }
        if (!isShootStateOnCooldown)
        {
            OnShootState();
            return;
        }
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero,Time.fixedDeltaTime * decelerationSpeed);
    }

    #endregion

    #region  Shoot state

    protected virtual void OnShootState()
    {
        currentState = State.Shoot;
    }

    protected virtual void FixedUpdateShootState()
    {
        direction = player.transform.position - transform.position;

        //Smooth slowing down of the enemy when it's near player
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero,Time.fixedDeltaTime * decelerationSpeed);

        //When the player is too far away
        if (direction.sqrMagnitude < (distanceToShootFrom * distanceToShootFrom)) return;
        OnShootStateExit();
        OnChaseState();
    }

    void OnShootStateExit()
    {
        isShootStateOnCooldown = true;
        StartCoroutine(CountdownShootStateCooldown());
    }

    IEnumerator CountdownShootStateCooldown()
    {
        yield return new WaitForSeconds(cooldownOnShooting);
        isShootStateOnCooldown = false;
    }
    
    protected void Shoot()
    {
        handLogic.SpawnProjectile();
    }

    #endregion
    
    #region  Special attack

    protected virtual void OnSpecialAttack()
    {
        currentState = State.SpecialAttack;
    }
    
    protected virtual void FixedUpdateSpecialAttackState()
    {

        //Smooth slowing down of the enemy when it's near player
        rb.linearVelocity = Vector2.zero;
    }
    #endregion


}
