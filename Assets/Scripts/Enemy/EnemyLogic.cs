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
    }

    void FixedUpdate()
    {

    }
    
    void CheckIfPlayerIsInSight()
    {

    }
    void CheckIfCanShoot()
    {

    }
    void Shoot()
    {
        hand.GetComponent<EnemyHandLogic>().SpawnProjectile();
        AudioManager.instance.PlaySound("shoot");
    }
}
