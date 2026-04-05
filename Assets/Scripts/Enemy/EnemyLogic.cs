using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] [RequireComponent(typeof(AnimationManager))]
public class EnemyLogic : MonoBehaviour
{
    Rigidbody2D rb;
    GameObject player;
    AnimationManager animationManager;
    Vector2 direction;

    [HideInInspector]public bool isPlayerInSight = false;

    [Header("Movement")]
    [Range(1f,10f)] [SerializeField] [Tooltip("Speed which the enemy is moving towards the player")]
    private float movementSpeed = 1f;
    [Range(1f, 10f)] [SerializeField] [Tooltip("Speed which the enemy decacelarates after the player is too close")]
    private float deacelarationSpeed = 3f;

    [Range(1f, 10f)] [SerializeField]
    private float distanceToShootFrom = 1f;
    [Range(1f, 20f)] [SerializeField]
    public float viewDistance = 1f;

    [Header("Enemy's hand")]
    [SerializeField]
    private GameObject hand;
    

    [Space]
    [Header("Misc")]
    public EnemySpawner.EnemyTiers tier;
    [SerializeField] [Range(0.5f, 10f)] float cooldownOnShooting = 2f;


    public enum State{Idle, Chase, Shoot}
    State currentState;

    void Start()
    {
        //Just for error prevention
        if (hand == null) Destroy(gameObject);

        rb = GetComponent<Rigidbody2D>();
        animationManager = GetComponent<AnimationManager>();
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
    void FixedUpdate()
    {
        switch (currentState)
        {
            case State.Chase: FixedUpdateChaseState(); break;
            case State.Shoot: FixedUpdateShootState(); break;
        }
    }

    public State GetState()
    {
        return currentState;
    }

    #region Idle state

    void OnIdleState()
    {
        StartCoroutine(PlayIdleAnim());
        currentState = State.Idle;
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
        while (currentState == State.Idle)
        {
            int delay = UnityEngine.Random.Range(1, 11);
            yield return new WaitForSeconds(delay);

            animationManager.PlayAnimation("idleAnimation");
        }
    }

    #endregion

    #region  Chase state

    void OnChaseState()
    {
        currentState = State.Chase;
        CancelInvoke();
    }

    void FixedUpdateChaseState()
    {
        direction = player.transform.position - transform.position;

        rb.linearVelocity = direction.normalized * movementSpeed;

        //If the player is in shooting distance to the enemy
        if(direction.sqrMagnitude < (distanceToShootFrom * distanceToShootFrom))
        {
            OnShootState();
        }
    }

    #endregion

    #region  Shoot state

    void OnShootState()
    {
        currentState = State.Shoot;
        InvokeRepeating(nameof(Shoot), 0, cooldownOnShooting);
    }

    void FixedUpdateShootState()
    {
        direction = player.transform.position - transform.position;

        //Smooth slowing down of the enemy when it's near player
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, Time.fixedDeltaTime * deacelarationSpeed);

        if(direction.sqrMagnitude > (distanceToShootFrom * distanceToShootFrom))
        {
            OnChaseState();
        }
    }

    void Shoot()
    {
        hand.GetComponent<EnemyHandLogic>().SpawnProjectile();
        AudioManager.instance.PlaySound("shoot");
    }

    #endregion


}
