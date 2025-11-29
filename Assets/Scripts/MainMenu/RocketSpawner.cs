using UnityEngine;

public class RocketSpawner : MonoBehaviour
{
    [SerializeField]private GameObject rocket;
    [SerializeField]public GameObject point;

    void Start()
    {
        InvokeRepeating(nameof(SpawnRocket), 5.0f, 5.0f);
    }

    private void SpawnRocket()
    {
        foreach (GameObject point in GameObject.FindGameObjectsWithTag("PointParticle"))
        {
            Destroy(point);
        }

        float yAxis = Random.Range(10, -10);
        float xAxis;
        Vector2 target;

        //The rocket will fly from either up or down
        if(yAxis >= 7 || yAxis <= -7)
        {
            //Generates xPosition alongside where the screen is not outside of it's boundries because the y value is already outside
            xAxis = Random.Range(11, -11);
        }
        //The rocket will fly from either right or left
        else
        {
            xAxis = Random.Range(11, 13);
            //If return -1 then rocket spawn on the right, if return 1 then rocket spawn on the left
            int sign = Random.value < 0.5f ? -1 : 1;
            xAxis *= sign;
        }
        
        //Adds random decimal points to positions
        xAxis += Random.value;
        yAxis += Random.value;

        //Negates the rocket position so the rocket will fly to the exact other end of the screen
        target = -new Vector2(xAxis, yAxis);
        //Creates an instance of the rocket
        GameObject rocketInst = Instantiate(rocket);
        rocketInst.transform.position = new Vector3(xAxis, yAxis, 0);

        //Moves the rocket towards 
        RocketLogic rl = rocketInst.GetComponent<RocketLogic>();
        rl.target = target;

        //Spawns a point
        float distance = Random.Range(-5, 5);
        Vector2 pointPos = new Vector2(xAxis, yAxis).normalized * distance;
        GameObject pointInst = Instantiate(point);
        pointInst.transform.position = pointPos;
        pointInst.transform.localScale = new Vector2(0.4f, 0.4f);

        Debug.Log($"Spawned a rocket at x:{xAxis} and y:{yAxis}");
    }
}
