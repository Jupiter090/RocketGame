using UnityEngine;

public class PointsCollision : MonoBehaviour
{
    public GameObject pointPoofGO;

    void OnTriggerEnter2D(Collider2D collision)
    {
        //Adds score
        ScriptReferences.instance.uiManager.AddScore();

        //Plays 'poof' particles
        GameObject GO = Instantiate(pointPoofGO);
        GO.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
        ParticleSystem PS = GO.GetComponent<ParticleSystem>();
        PS.Play();

        ScriptReferences.instance.pointSpawner.RemovePoint(gameObject);

        //Adds time to player
        ScriptReferences.instance.timerSystem.AddTime(5f);
        ScriptReferences.instance.uiManager.SetPlusSecondsTextVis(0.5f, 5f);

        //Plays sound
        AudioManager.instance.PlaySound("positive1");

        Destroy(gameObject);
    }
}