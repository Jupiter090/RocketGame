using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TouchControl : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject centre;
    RectTransform centreRectTransform;
    [SerializeField] GameObject touchDot;
    RectTransform touchDotRectTransform;
    [SerializeField] GameObject joyStick;
    [SerializeField] GameObject shootBtn;

    GameObject player;
    Rigidbody2D playerController;
    Camera mainCamera;

    [SerializeField] Renderer backgroudRenderer;

    [Space] [Header("Movement")]
    [Range(1f, 100f)] [SerializeField] float speed = 1f;
    float speedMultiplier;
    ParticleSystem wooshParticles;

    bool isFirstTouch = true;
    bool playedSound = false;
    bool hasEnded = false;

    [Space] [Header("Misc")]
    [SerializeField] TimerSystem timerSystem;

    Touchscreen touchScreen;
    bool isTouching;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<Rigidbody2D>();
        touchDotRectTransform = touchDot.GetComponent<RectTransform>();
        centreRectTransform = centre.GetComponent<RectTransform>();
        mainCamera = Camera.main;

        touchScreen = Touchscreen.current;
        if (touchScreen == null)
        {
            Debug.LogAssertion("Couldn't find any touch screens!");
            enabled = false;
        }
    }

    void Update()
    {
        //When game has ended no movements is allowed
        if (hasEnded) return;
        if (touchScreen.touches.Count == 0) return;

        var touch = touchScreen.touches[0];

        //Shows joystick when player touches the screen
        if (touch.press.wasPressedThisFrame)
        {
            joyStick.SetActive(true);
            Vector2 touchPos = touchScreen.touches[0].position.value;

            joyStick.transform.position = new Vector3(touchPos.x, touchPos.y, 1);
            isTouching = true;

        }

        //Hides joystick when player stops touching the screen
        if (touch.press.wasReleasedThisFrame)
        {
            joyStick.SetActive(false);
            isTouching = false;

        }
        SetTouchDotPos();
    }

    public void Initialize(ParticleSystem particles)
    {
        wooshParticles = particles;
        if (wooshParticles != null) return;
        Debug.LogAssertion("The whoosh particles in touch control wasn't set! Disabling touch control!");
        enabled = false;
    }

    void FixedUpdate()
    {
        //Calculates x and y distances between touch and center
        Vector2 move = touchDot.transform.position - centre.transform.position;
        float moveX = move.x;
        float moveY = move.y;

        playerController.linearVelocity = speed * speedMultiplier * Time.fixedDeltaTime * new Vector2(moveX, moveY);

        //Rotates player based on which directions it's moving
        if(moveX != 0 || moveY != 0)
        {
            float angle = MathF.Atan2(moveY, moveX) * Mathf.Rad2Deg;
            player.transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        }

        //Scrolls background
        backgroudRenderer.transform.position = new Vector2(mainCamera.transform.position.x, mainCamera.transform.position.y);
    }

    void SetTouchDotPos()
    {
        //Sets touchDot to center if players isn't touching the screen
        if (!isTouching)
        {
            touchDot.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 0f, 0f);

            //Disables particles behind player, if player isn't touching the screen
            if (wooshParticles.isPlaying) wooshParticles.Stop();
            if (playedSound)
            {
                AudioManager.instance.StopSound("rocketExhaust");
                playedSound = false;
            }
            return;
        }
        if (isFirstTouch)
        {
            timerSystem.StartTimer();
            isFirstTouch = false;
        }

        //If the player press on the shoot button, the game register joystick
        if((joyStick.transform.position - shootBtn.transform.position).sqrMagnitude <= 500 * 500)
        {
            joyStick.SetActive(false);
            return;
        }

        //Sets the touchDot to touch position
        touchDotRectTransform.transform.position = new Vector3(touchScreen.touches[0].position.value.x, touchScreen.touches[0].position.value.y, 0);
        
        //Limits touchDot to a radius of 125 from center
        Vector2 direction = touchDot.transform.position - centre.transform.position;
        float distance = direction.magnitude;
        if(distance > 125f)
        {
            direction = direction.normalized * 125;
            touchDotRectTransform.anchoredPosition = centreRectTransform.anchoredPosition + direction;
        }

        //Activates particles behind player, but only if player is touching the screen
        if (wooshParticles.isStopped) wooshParticles.Play();

        if (!playedSound)
        {
            AudioManager.instance.PlaySound("rocketExhaust");
            playedSound = true;
        }
    }

    public void StopMovement()
    {
        joyStick.SetActive(false);
        touchDot.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 0f, 0f);
        //Disables particles behind player
        if (wooshParticles.isPlaying) wooshParticles.Stop();
        if (playedSound)
        {
            AudioManager.instance.StopSound("rocketExhaust");
            playedSound = false;
        }

        playerController.linearVelocity = Vector2.zero;
    }

    public void SetSpeedMultiplier(float amount)
    {
        speedMultiplier = amount;
    }
    public float GetSpeedMultiplier()
    {
        return speedMultiplier;
    }
    public bool HasEnded()
    {
        return hasEnded;
    }
    public void SetHasEnded(bool hasEnded)
    {
        this.hasEnded = hasEnded;
    }
}
