using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyLogic : MonoBehaviour
{
    private Rigidbody2D rb;
    private GameObject player;
    private bool wasPlayerInSight = false;
    [HideInInspector]public bool isPlayerInSight = false;
    private bool isShooting = false;

    [Header("Movement")]
    [Range(1f,10f)] [SerializeField] [Tooltip("Speed which the enemy is moving towards the player")]
    private float movementSpeed = 1f;
    [Range(1f, 10f)] [SerializeField] [Tooltip("Speed which the enemy decacelarates after the player is too close")]
    private float deacelarationSpeed = 3f;

    [Range(1f, 10f)] [SerializeField]
    private float minimumDistanceFromPlayer = 1f;
    [Range(1f, 20f)] [SerializeField]
    public float viewDistance = 1f;

    [Header("Enemy's hand")]
    [SerializeField]
    private GameObject hand;
    

    [Space]
    [Header("Misc")]
    public EnemySpawner.EnemyTiers tier;

    float time = 0f;
    Vector2 distance;

    void Start()
    {
        //Just for error prevention
        if (hand == null) Destroy(gameObject);

        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        CheckIfPlayerIsInSight();
        CheckIfCanShoot();
    }

    void FixedUpdate()
    {
        //Makes sure that if the player wasn't close enough to the enemy it doesn't start moving towards the player
        if(!wasPlayerInSight) return;
        float distance = (player.transform.position - transform.position).magnitude;
        Vector2 direction = (player.transform.position - transform.position).normalized;
        Vector2 velocity = direction * movementSpeed;
        

        if(distance > minimumDistanceFromPlayer){
            rb.linearVelocity = velocity;
        }
        else
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, Time.fixedDeltaTime * deacelarationSpeed);
        }
    }
    
    void CheckIfPlayerIsInSight()
    {
        //Checks if player is in the radius around the enemy
        distance = player.transform.position - transform.position;
        if(distance.sqrMagnitude > viewDistance*viewDistance) {isPlayerInSight = false; return;}
        //Makes sure when player leave the field of view of enemy it takes at least 2 seconds to comeback into it and start shooting againg,
        //otherwise player could just jumpt inbetween in and out of the view and the enemy would shoot ridiculous amount
        if(time < 2f) return;
        isPlayerInSight = true;
        wasPlayerInSight = true; 
    }
    void CheckIfCanShoot()
    {
        if(!isPlayerInSight)
        {
            CancelInvoke(nameof(Shoot));
            isShooting = false;
            time+=Time.deltaTime;
            return;
        }
        if(isShooting) return;
        time=0f;
        isShooting = true;
        InvokeRepeating(nameof(Shoot), 0f, 2f);
    }
    void Shoot()
    {
        hand.GetComponent<EnemyHandLogic>().SpawnProjectile();
        AudioManager.instance.PlaySound("shoot");
    }
}
