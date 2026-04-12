using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AnimationManager : MonoBehaviour
{
    [SerializeField] AnimationBase[] animations;

    SpriteRenderer spriteRenderer;
    Sprite defaultState;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        defaultState = spriteRenderer.sprite;
    }

    public void PlayAnimation(string name)
    {
        AnimationBase animation = null;
        ;
        //Finds the animation in the array
        foreach(var ani in animations)
        {
            if (ani.animationName != name) continue;
            animation = ani;
        }

        //If the animation wasn't found in the list of animations for this object
        if (animation == null)
        {
            Debug.LogWarning($"Animation with name {name} wasn't found, \n" +
                             "not going playing any animation!");
            return;
        }

        StartCoroutine(DisplayAnimation(animation));
    }

    IEnumerator DisplayAnimation(AnimationBase animation)
    {
        foreach(Sprite frame in animation.frames)
        {
            spriteRenderer.sprite = frame;
            yield return new WaitForSeconds(animation.frameDelay);
        }

        //Returns to default state
        spriteRenderer.sprite = defaultState;
    }

    public float GetTimeOfAnimation(string name)
    {
        AnimationBase animation = null;
        ;
        //Finds the animation in the array
        foreach(var ani in animations)
        {
            if (ani.animationName != name) continue;
            animation = ani;
        }

        //If the animation wasn't found in the list of animations for this object
        if (animation == null)
        {
            Debug.LogWarning($"Animation with name {name} wasn't found, \n" +
                             "not going playing any animation!");
            return 0;
        }
        
        return animation.frameDelay * animation.frames.Length;
    }
}
