using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    public GameObject Player;
    public SpriteRenderer sr;
    public ParticleSystem ps;
    PlayerStateList pState;
    public MasterCamera MC;
    SlidingBoi sB;

    public GameObject pauseMenu;
    public GameObject dedMenu;

    public bool isAlive = true;
    public bool isPaused;

    public bool left = false;
    public bool right = false;
    [Header("Horizontal Movement Settings")]
    public float moveSpeed = 10f;
    public float xAxis;
    public float yAxis;
    public Animator anim;
    public CapsuleCollider2D jumpCC2D;
    public CapsuleCollider2D normCC2D;
    public CapsuleCollider2D slideCC2D;

    [Header("Bools")]
    [field: SerializeField] public bool isMoving { get; private set; }
    [field: SerializeField] public bool isJumping { get; private set; }
    [field: SerializeField] public bool isFalling { get; private set; }
    [field: SerializeField] public bool isStartSlide { get; private set; }
    [field: SerializeField] public bool isSliding { get; private set; }
    public bool isGroundSlamming = false;

    [Header("Raycast Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float rayDistance = 1.5f;
    [SerializeField] private float alignSpeed = 10f;

    [Header("Slide Settings")]
    public float slideSpeed = 20f;
    public bool SlideEnd = false;
    public float slideDuration = 0f;

    [Header("Fall Gravity Settings")]
    public float baseGravity = 1f;
    public float fallGravityIncrease = 2.5f;
    public float maxGravityScale = 5f;

    [Header("Vertical Movement Settings")]
    public float jumpForce = 5f;
    [SerializeField] private int jumpBufferFrames;
    [SerializeField] private float coyoteTime;
    [SerializeField] private int maxAirJumps;
    public float downSlamSpeed = 30f;
    private int airJumpCounter;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private float slamBounceTimer = 0f;

    [Header("Ground Check Settings")]
    public bool Grounded = false;
    [SerializeField] private Transform groundCheckPoint;
    private Vector3 lastStandingPosition;

    public static PlayerMovement Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        pState = GetComponent<PlayerStateList>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        lastStandingPosition = transform.position;
    }

    void Update()
    {
        TogglePause();
        if (!isPaused)
        {
            if (isAlive)
            {
                if (Grounded && !pState.sliding && !isGroundSlamming)
                {
                    lastStandingPosition = transform.position;
                }
                if (slamBounceTimer > 0f)
                {
                    slamBounceTimer -= Time.deltaTime;
                }

                GetInputs();
                CheckSlamCancel();
                Move();
                Flip();
                Jump();
                BetterFall();
                DownSlam();

                if (Input.GetKey(KeyCode.LeftShift) && right && !left)
                {
                    pState.startSliding = true;
                    SlideEnd = false;
                }
                else if (Input.GetKey(KeyCode.LeftShift) && !left && !right)
                {
                    pState.startSliding = false;
                }

                if (Input.GetKey(KeyCode.LeftShift) && left && !right)
                {
                    pState.startSliding = true;
                    SlideEnd = false;
                }
                else if (Input.GetKey(KeyCode.LeftShift) && !left && !right)
                {
                    pState.startSliding = false;
                }

                if (Input.GetKey(KeyCode.LeftShift))
                {
                    slideDuration += Time.deltaTime;
                }
                else
                {
                    slideDuration = 0f;
                }

                if (pState.jumping)
                {
                    jumpCC2D.enabled = true;
                    normCC2D.enabled = false;
                    slideCC2D.enabled = false;
                }
                else
                {
                    jumpCC2D.enabled = false;
                    if (Grounded && !pState.sliding)
                    {
                        normCC2D.enabled = true;
                        jumpCC2D.enabled = false;
                        slideCC2D.enabled = false;
                    }
                    else if (Grounded && pState.sliding)
                    {
                        normCC2D.enabled = false;
                        jumpCC2D.enabled = false;
                        slideCC2D.enabled = true;
                    }
                }

                UpdateAnimations();
            }
        }
    }

    public void TogglePause()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0f : 1f;
            pauseMenu.SetActive(isPaused);
        }
    }

    void CheckSlamCancel()
    {
        if (!isGroundSlamming)
        {
            return;
        }

        SimpleBungeeGrapple grapple = GetComponent<SimpleBungeeGrapple>();
        bool grappling = grapple != null && grapple.isGrappling;

        if (Grounded || pState.sliding || grappling || Mathf.Abs(xAxis) > 0.1f || Input.GetKeyDown(KeyCode.LeftShift))
        {
            isGroundSlamming = false;
        }
    }

    public void Respawn()
    {
        transform.position = lastStandingPosition;
        transform.rotation = Quaternion.identity;

        rb.linearVelocity = Vector2.zero;
        isGroundSlamming = false;
        pState.jumping = false;
        pState.sliding = false;
        isAlive = true;
        sr.enabled = true;

        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (dedMenu != null) dedMenu.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
    }

    void FixedUpdate()
    {
        SimpleBungeeGrapple grapple = GetComponent<SimpleBungeeGrapple>();
        if (grapple != null && grapple.isGrappling)
        {
            return;
        }

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, rayDistance, groundLayer);

        if (hit.collider != null)
        {
            Quaternion targetRotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, alignSpeed * Time.fixedDeltaTime);
        }
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.identity, alignSpeed * Time.fixedDeltaTime);
        }
    }

    void GetInputs()
    {
        xAxis = Input.GetAxisRaw("Horizontal");
        yAxis = Input.GetAxisRaw("Vertical");
    }

    public void Move()
    {
        if (isGroundSlamming)
        {
            return;
        }
        else if (!isGroundSlamming)
        {
            SimpleBungeeGrapple grapple = GetComponent<SimpleBungeeGrapple>();
            if (pState.sliding || isGroundSlamming || (grapple != null && grapple.isGrappling))
            {
                return;
            }

            if (!Grounded && Mathf.Abs(rb.linearVelocity.x) > moveSpeed && Mathf.Sign(rb.linearVelocity.x) == Mathf.Sign(xAxis))
            {
                return;
            }

            rb.linearVelocity = new Vector2(moveSpeed * xAxis, rb.linearVelocity.y);
        }
    }

    public void DownSlam()
    {
        if (Input.GetKeyDown(KeyCode.S) && !Grounded && !isGroundSlamming)
        {
            isGroundSlamming = true;
            rb.linearVelocity = new Vector2(0f, -downSlamSpeed);
            anim.SetBool("GroundSlam", true);
        }
    }

    void Jump()
    {
        if (isGroundSlamming)
        {
            return;
        }

        if (Grounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Space) && coyoteTimeCounter > 0f)
        {
            float currentJumpPower = slamBounceTimer > 0f ? jumpForce * 1.25f : jumpForce;
            slamBounceTimer = 0f;

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, currentJumpPower);
            pState.jumping = true;
            Grounded = false;

            coyoteTimeCounter = 0f;

            anim.ResetTrigger("Landed");
            anim.SetTrigger("Jumping");
        }

        if (Input.GetKeyUp(KeyCode.Space) && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
    }

    void BetterFall()
    {
        if (isGroundSlamming)
        {
            return;
        }

        if (rb.linearVelocity.y < 0f && !Grounded)
        {
            rb.gravityScale += fallGravityIncrease * Time.deltaTime;
            if (rb.gravityScale > maxGravityScale)
            {
                rb.gravityScale = maxGravityScale;
            }
        }
        else
        {
            rb.gravityScale = baseGravity;
        }
    }

    void Flip()
    {
        if (pState.sliding || isGroundSlamming)
        {
            return;
        }

        if (xAxis < 0)
        {
            transform.localScale = new Vector2(-1f, transform.localScale.y);
            left = true;
            right = false;
        }
        else if (xAxis > 0)
        {
            transform.localScale = new Vector2(1f, transform.localScale.y);
            right = true;
            left = false;
        }
    }

    public void UpdateAnimations()
    {
        SimpleBungeeGrapple grapple = GetComponent<SimpleBungeeGrapple>();
        bool grappling = grapple != null && grapple.isGrappling;

        if (grappling)
        {
            anim.SetBool("GrappleActive", true);
            anim.SetBool("GroundSlam", false);
            anim.SetBool("Idle", false);
            anim.SetBool("Moving", false);
            anim.SetBool("Falling", false);
            anim.SetBool("Sliding", false);
            return;
        }

        anim.SetBool("GrappleActive", false);

        if (isGroundSlamming)
        {
            anim.SetBool("GroundSlam", true);
            anim.SetBool("Idle", false);
            anim.SetBool("Moving", false);
            anim.SetBool("Falling", false);
            anim.SetBool("Sliding", false);
            return;
        }

        anim.SetBool("GroundSlam", false);

        bool sliding = pState.sliding;
        bool falling = rb.linearVelocity.y < -0.1f && !Grounded && !sliding;
        bool moving = Mathf.Abs(xAxis) > 0.1f && Grounded && !sliding;
        bool idle = !moving && Grounded && !sliding;

        anim.SetBool("Sliding", sliding);
        anim.SetBool("Falling", falling);
        anim.SetBool("Moving", moving);
        anim.SetBool("Idle", idle);
    }
    
    private IEnumerator DeathCycle()
    {
        yield return new WaitForSeconds(0f);
        sr.enabled = false;
        ps.Play();
        dedMenu.SetActive(true);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            if (!Grounded)
            {
                anim.ResetTrigger("Jumping");
                anim.SetTrigger("Landed");
            }

            if (isGroundSlamming)
            {
                slamBounceTimer = 0.2f;

                if (MC != null)
                {
                    MC.TriggerHeavyThud();
                }

                if (Input.GetKey(KeyCode.LeftShift) || Mathf.Abs(transform.rotation.z) > 0.05f)
                {
                    float faceDir = right ? 1f : -1f;
                    rb.linearVelocity = new Vector2(faceDir * slideSpeed * 1.3f, 0f);
                    pState.sliding = true;
                }
            }

            Grounded = true;
            pState.jumping = false;
            isGroundSlamming = false;
        }
        if (other.gameObject.CompareTag("Falling Box"))
        {
            MC.cameraOffset.y = -5;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            Grounded = false;
        }
        if (other.gameObject.CompareTag("Falling Box"))
        {
            MC.cameraOffset.y = 0;
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Die"))
        {
            isAlive = false;
            StartCoroutine(DeathCycle());
        }
    }
}