using UnityEngine;

public class PointLogic : MonoBehaviour
{
    [SerializeField]private GameObject pointPoofGO;

    void OnTriggerEnter2D(Collider2D collision)
    {
        //Plays 'poof' partciles
        GameObject GO =Instantiate(pointPoofGO);
        GO.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
        ParticleSystem PS = GO.GetComponent<ParticleSystem>();
        PS.Play();

        Destroy(gameObject);
    }
}
