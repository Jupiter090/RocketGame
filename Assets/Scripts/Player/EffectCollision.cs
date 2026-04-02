using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(PowerUp))]
public class EffectCollision : MonoBehaviour
{
    [SerializeField] GameObject ponitPoofGO;

    PowerUp powerUp;

    void Start()
    {
        powerUp = GetComponent<PowerUp>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //If the point is touched like player's projectile it will not count as collected
        if(!collision.gameObject.CompareTag("Player")) return;

        //Plays 'poof' particles
        GameObject particles =Instantiate(ponitPoofGO);
        particles.transform.position = new Vector3(transform.position.x, transform.position.y, -10);

        powerUp.ApplyPowerUp();
        
        ScriptReferences.instance.pointSpawner.RemovePowerUp(gameObject, powerUp);
        
        AudioManager.instance.PlaySound("effectPickUp");
        Destroy(particles, 2f);
        Destroy(gameObject);
    }
}
