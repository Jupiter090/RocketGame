using UnityEngine;

public class PointsCollision : MonoBehaviour
{
    public GameObject pointPoofGO;

    public static float plusTime = 5f;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.gameObject.CompareTag("Player")) return;
        //Adds score
        ScriptReferences.instance.uiManager.AddScore(1);

        //Plays 'poof' particles
        GameObject GO = Instantiate(pointPoofGO);
        GO.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
        ParticleSystem PS = GO.GetComponent<ParticleSystem>();
        PS.Play();

        ScriptReferences.instance.pointSpawner.RemovePoint(gameObject);

        //Adds time to player
        ScriptReferences.instance.timerSystem.AddTime(plusTime);
        ScriptReferences.instance.uiManager.SetPlusSecondsTextVis(0.5f, plusTime);

        //Plays sound
        AudioManager.instance.PlaySound("positive1");

        Destroy(GO, 2f);    
        Destroy(gameObject);
    }
}