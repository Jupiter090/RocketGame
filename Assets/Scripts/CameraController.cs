using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject localPoint;
    private GameObject player;

    public bool isCentered = true;
    
    [Range(1f, 20f)]
    public float cameraSpeed = 1f;

    public void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        //Stops moving camera once the game has ended
        if(TouchControl.hasEnded) return;

        Vector2 direction = player.transform.position - transform.position;
        float distance = direction.magnitude;
        if(distance >= 4)
        {
            direction = direction.normalized * 4.1f;
            Vector3 pos = new Vector3(player.transform.position.x - direction.x, player.transform.position.y - direction.y, -10);
            transform.position = pos;
        }
    }
}
