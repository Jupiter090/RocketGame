using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(PowerUp))]
public class EffectCollision : MonoBehaviour
{
    [SerializeField]private GameObject ponitPoofGO;

    private PowerUp powerUp;

    private void Start()
    {
        powerUp = GetComponent<PowerUp>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.gameObject.CompareTag("Player")) return;

        //Plays 'poof' particles
        GameObject GO =Instantiate(ponitPoofGO);
        GO.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
        ParticleSystem PS = GO.GetComponent<ParticleSystem>();
        PS.Play();

        powerUp.ApplyPowerUp();
        
        ScriptReferences.instance.pointSpawner.RemoveEffect(gameObject, powerUp);
        
        AudioManager.instance.PlaySound("effectPickUp");
        Destroy(GO, 2f);
        Destroy(gameObject);
    }
}
