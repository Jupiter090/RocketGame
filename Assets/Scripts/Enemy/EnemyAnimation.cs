using System.Collections;
using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    [SerializeField]
    private Sprite[] frames;
    private Sprite normalState;
    private SpriteRenderer spriteRenderer;

    [SerializeField] [Range(0.01f, 1f)]
    float frameDelay = 0.1f;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        normalState = spriteRenderer.sprite;

        StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        while (true)
        {
            //Random delay, basically the inbetween state
            float delay = Random.Range(1, 11);
            yield return new WaitForSeconds(delay);

            foreach(Sprite frame in frames)
            {
                spriteRenderer.sprite = frame;
                yield return new WaitForSeconds(frameDelay);
            }
            //Return to the normal state
            spriteRenderer.sprite = normalState;
        }
    }

}
