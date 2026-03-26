using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TouchControl : MonoBehaviour
{
    public GameObject centre;
    public GameObject touchDot;
    public GameObject joyStick;
    [SerializeField]
    private GameObject shootBtn;

    private GameObject player;
    private Rigidbody2D playerController;

    public Renderer backgroudRenderer;

    [Range(1f, 100f)]
    [SerializeField] private float speed = 1f;
    public float speedMultiplier;
    public static ParticleSystem wooshParticles;

    private bool isFirstTouch = true;
    private bool playedSound = false;
    public static bool hasEnded;
    public static bool buttonPressed = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerController = player.GetComponent<Rigidbody2D>();
        hasEnded = false;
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
        float moveX = Vector2.Distance(new Vector2(centre.transform.position.x, 0), new Vector2(touchDot.transform.position.x, 0));
        float moveY = Vector2.Distance(new Vector2(0, centre.transform.position.y), new Vector2(0, touchDot.transform.position.y));

        //If touchDot is to the left of center or down to center it negates the axis
        if (centre.transform.position.x > touchDot.transform.position.x) moveX = -moveX;
        if (centre.transform.position.y > touchDot.transform.position.y) moveY = -moveY;

        playerController.linearVelocity = new Vector2(moveX, moveY) * speed * speedMultiplier * Time.fixedDeltaTime;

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
            ScriptReferences.instance.timerSystem.StartTimer();
            isFirstTouch = false;
        }

        //If the player press on the shoot button, the game register joystick
        if((buttonPressed && Input.touchCount <= 1) || Vector2.Distance(joyStick.transform.position, shootBtn.transform.position) <= 500)
        {
            touchDot.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 0f, 0f);
            joyStick.SetActive(false);

            //Disables particles behind player, if player isn't touching the screen
            if (wooshParticles.isPlaying) wooshParticles.Stop();
            if (playedSound)
            {
                AudioManager.instance.StopSound("rocketExhaust");
                playedSound = false;
            }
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
}
