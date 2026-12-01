using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class SimpleBungeeGrapple : MonoBehaviour
{
    public PlayerMovement pm;
    public PlayerStateList pState;
    public Animator anim;
    public LayerMask grappleLayer;
    public float maxDistance = 15f;

    [Header("Custom Slime Rope & Rotation")]
    public Transform grappleTip;
    public Material ropeMaterial;
    public float ropeWidth = 0.25f;

    [Header("Bungee Feel")]
    public float stiffness = 35f;
    public float damping = 2.5f;
    public float swingCurveForce = 25f;

    [HideInInspector] public bool isGrappling = false;
    [HideInInspector] public bool isAnimatingGrapple = false;

    private LineRenderer line;
    private Rigidbody2D rb;
    private PlayerMovement player;

    private Vector2 anchor;
    private float restLength;

    void Start()
    {
        pState = GetComponent<PlayerStateList>();
        anim = GetComponent<Animator>();
        line = GetComponent<LineRenderer>();
        rb = GetComponent<Rigidbody2D>();
        player = GetComponent<PlayerMovement>();

        if (ropeMaterial != null)
        {
            line.material = ropeMaterial;
        }
        line.startWidth = ropeWidth;
        line.endWidth = ropeWidth;
        line.textureMode = LineTextureMode.Tile;
        line.enabled = false;
    }

    void Update()
    {
        if (!pm.isPaused)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Shoot();
            }
            else if (Input.GetMouseButtonUp(0))
            {
                Release();
            }
        }
    }

    void LateUpdate()
    {
        if (isGrappling)
        {
            Vector2 aimDirection = anchor - (Vector2)transform.position;
            transform.up = aimDirection;

            if (aimDirection.x < 0f)
            {
                transform.localScale = new Vector3(-1f, 1f, 1f);
                player.left = true;
                player.right = false;
                transform.Rotate(0f, 0f, -45f);
            }
            else
            {
                transform.localScale = new Vector3(1f, 1f, 1f);
                player.right = true;
                player.left = false;
                transform.Rotate(0f, 0f, 45f);
            }

            Vector3 startPos = grappleTip != null ? grappleTip.position : transform.position;
            startPos.z = 0f;

            line.SetPosition(0, anchor);
            line.SetPosition(1, startPos);
        }
        else if (!player.Grounded && !pState.sliding)
        {
            transform.eulerAngles = Vector3.zero;
        }
    }

    void FixedUpdate()
    {
        if (!isGrappling)
        {
            return;
        }

        player.Grounded = false;
        rb.gravityScale = player.baseGravity;

        Vector2 toAnchor = anchor - (Vector2)transform.position;
        float currentDistance = toAnchor.magnitude;
        Vector2 pullDirection = toAnchor.normalized;

        if (currentDistance > restLength)
        {
            float stretch = currentDistance - restLength;

            Vector2 pullForce = pullDirection * (stretch * stiffness);
            Vector2 brakeForce = -pullDirection * (Vector2.Dot(rb.linearVelocity, pullDirection) * damping);

            rb.AddForce(pullForce + brakeForce);

            float moveInput = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(moveInput) > 0.1f)
            {
                Vector2 curveDirection = new Vector2(pullDirection.y, -pullDirection.x);
                rb.AddForce(curveDirection * moveInput * swingCurveForce);
            }
        }
    }

    void Shoot()
    {
        Vector2 origin = grappleTip != null ? (Vector2)grappleTip.position : (Vector2)transform.position;
        Vector2 mousePos = GetMousePosition();
        Vector2 direction = mousePos - origin;

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, maxDistance, grappleLayer);

        if (hit.collider != null)
        {
            isGrappling = true;
            anchor = hit.point;
            restLength = Vector2.Distance(transform.position, anchor) * 0.85f;

            Vector3 startPos = grappleTip != null ? grappleTip.position : transform.position;
            startPos.z = 0f;

            line.positionCount = 2;
            line.SetPosition(0, anchor);
            line.SetPosition(1, startPos);
            line.enabled = true;
        }
    }

    void Release()
    {
        if (!isGrappling)
        {
            return;
        }

        isGrappling = false;
        line.enabled = false;
    }

    Vector2 GetMousePosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        float distanceToZero = -ray.origin.z / ray.direction.z;
        return ray.GetPoint(distanceToZero);
    }
}