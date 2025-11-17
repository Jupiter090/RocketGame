using UnityEngine;

public class EffectCollision : MonoBehaviour
{
    public GameObject ponitPoofGO;

    void OnTriggerEnter2D(Collider2D collision)
    {
        //Plays 'poof' partciles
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
            default:
                Debug.Log("Tried to give an effect but there wasn't any effect found with this name!", transform.gameObject);
                Debug.Log(transform.gameObject.name);
                break;
        }
        ScriptReferences.instance.pointSpawner.RemoveEffect(gameObject, transform.gameObject.name.Replace("(Clone)", ""));

        Destroy(gameObject);
    }
}
