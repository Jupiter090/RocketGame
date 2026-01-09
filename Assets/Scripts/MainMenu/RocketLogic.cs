using UnityEngine;

public class RocketLogic : MonoBehaviour
{
    public Vector2 target;

    [SerializeField]private Rigidbody2D rb;

    void Update()
    {
        Vector2 dir = target + (Vector2)transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        if(Vector2.Distance(target, transform.position) <= 0.1f)
        {
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = target;
    }
}
