using System;
using UnityEngine;

public class TouchControl : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject centre;
    [SerializeField] GameObject touchDot;
    [SerializeField] GameObject joyStick;
    [SerializeField] GameObject shootBtn;

    private GameObject player;
    private Rigidbody2D playerController;

    [SerializeField] Renderer backgroudRenderer;

    [Space] [Header("Movement")]
    [Range(1f, 100f)] [SerializeField] private float speed = 1f;
    float speedMultiplier;
    public static ParticleSystem wooshParticles;

    bool isFirstTouch = true;
    bool playedSound = false;
    bool hasEnded = false;

    [Space] [Header("Misc")]
    [SerializeField] TimerSystem timerSystem;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //When game has ended no movements is allowed
        if (hasEnded) return;

        //Shows joystick when player touches the screen
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            joyStick.SetActive(true);
            Vector2 touchPos = Input.GetTouch(0).position;
            RectTransform joyStickTransfrom = joyStick.GetComponent<RectTransform>();

            joyStick.transform.position = new Vector3(touchPos.x - joyStickTransfrom.rect.width / 2 - 20, touchPos.y - joyStickTransfrom.rect.height / 2 - 20, 1);
        }
        //Hides joystick when player stops touching the screen
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended)
        {
            joyStick.SetActive(false);
        }

        SetTouchDotPos();
    }

    void FixedUpdate()
    {
        //Calculates x and y distances between touch and centre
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
        backgroudRenderer.transform.position = new Vector2(Camera.main.transform.position.x, Camera.main.transform.position.y);
    }

    private void SetTouchDotPos()
    {
        //Sets touchDot to centre if players isn't touching the screen
        if (Input.touchCount == 0)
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
        if(Vector2.Distance(joyStick.transform.position, shootBtn.transform.position) <= 500)
        {
            joyStick.SetActive(false);
            return;
        }

        //Sets the touchDot to touch position
        touchDot.transform.position = Input.GetTouch(0).position;

        RectTransform touchDotRect = touchDot.GetComponent<RectTransform>();

        //Limits touchDot to a radius of 125 from center
        Vector2 direction = touchDot.transform.position - centre.transform.position;
        float distance = direction.magnitude;
        if(distance > 125f)
        {
            direction = direction.normalized * 125;
            touchDotRect.anchoredPosition = centre.GetComponent<RectTransform>().anchoredPosition + direction;
        }

        //Activates particles behind player, but only if player is touching the screen
        if (wooshParticles.isStopped) wooshParticles.Play();

        if (!playedSound)
        {
            AudioManager.instance.PlaySound("rocketExhaust");
            playedSound = true;
        }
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
