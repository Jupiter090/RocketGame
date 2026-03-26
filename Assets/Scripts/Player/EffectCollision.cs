using Unity.VisualScripting;
using UnityEngine;

public class EffectCollision : MonoBehaviour
{
    public GameObject ponitPoofGO;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.gameObject.CompareTag("Player")) return;

        //Plays 'poof' particles
        GameObject GO =Instantiate(ponitPoofGO);
        GO.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
        ParticleSystem PS = GO.GetComponent<ParticleSystem>();
        PS.Play();

        switch (transform.gameObject.name.Replace("(Clone)", ""))
        {
            case "SpeedEffect":
                //Puts speed effect on player for 5 seconds
                ScriptReferences.instance.effectGiver.GivePlayerSpeedEffect(5f);
                break;
            case "TimePowerUp":
                ScriptReferences.instance.effectGiver.TimePowerUp();
                break;
            case "ScoreMultiplier":
                ScriptReferences.instance.effectGiver.GivePlayerScoreMultiplier(15f);
                break;
            case "PointSpawnPowerUp":
                ScriptReferences.instance.effectGiver.ApplySpawnPointPU();
                break;
            case "MoneyPowerUp":
                ScriptReferences.instance.effectGiver.ApplyMoneyPU();
                break;
            case "ArrowUpgrade":
                ScriptReferences.instance.effectGiver.ApplyArrowUpgrade();
                break;
            default:
                Debug.Log("Tried to give an effect but there wasn't any effect found with this name!", transform.gameObject);
                Debug.Log(transform.gameObject.name);
                break;
        }
        /*
        ScriptReferences.instance.pointSpawner.RemoveEffect(gameObject, transform.gameObject.name.Replace("(Clone)", ""));
        */
        AudioManager.instance.PlaySound("effectPickUp");

        Destroy(GO, 2f);
        Destroy(gameObject);
    }
}
