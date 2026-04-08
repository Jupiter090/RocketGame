using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject localPoint;
    GameObject player;

    public bool isCentered = true;

    [SerializeField] TouchControl touchControl;

    public void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        //Stops moving camera once the game has ended
        if(touchControl.HasEnded()) return;

        Vector2 direction = player.transform.position - transform.position;
        float distance = direction.magnitude;
        if(distance >= 4)
        {
            direction = direction.normalized * 4.1f;
            Vector3 pos = new(player.transform.position.x - direction.x, player.transform.position.y - direction.y, -10);
            transform.position = pos;
        }
    }

    IEnumerator ShakeCamera(float time, float intensity)
    {
        Debug.Log("Shake");
        Vector3 originalPos = transform.position;
        float timeElapsed = 0f;
        while (timeElapsed < time)
        {
            timeElapsed += Time.deltaTime;
            Vector3 shakeOffset = new Vector3(Random.Range(-1f, 1f) * intensity, Random.Range(-1f, 1f) * intensity, -10);
            transform.position = transform.position + shakeOffset;
            
            yield return null;
        }
        transform.position = originalPos;
        yield return null;
    }

    public void ShakeCameraEffect(float time, float intensity)
    {
        StartCoroutine(ShakeCamera(time, intensity));
    }
}
