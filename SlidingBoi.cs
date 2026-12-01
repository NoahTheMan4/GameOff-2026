using System.Collections;
using UnityEngine;

public class SlidingBoi : MonoBehaviour
{
    PlayerStateList pState;
    PlayerMovement pMovement;

    public Rigidbody2D rb;

    public CapsuleCollider2D normBC2D;
    public CapsuleCollider2D slideBC2D;

    public bool isSlidingRight;
    public bool isSlidingLeft;

    public Animator anim;

    public float slideSpeed;
    public float bhopSpeedBoost = 1.5f;
    public float maxSlideSpeed = 24f;

    private bool isStationarySlide = false;

    void Start()
    {
        pState = GetComponent<PlayerStateList>();
        pMovement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        slideSpeed = Mathf.Abs(rb.linearVelocity.x);

        if (Input.GetKeyDown(KeyCode.LeftShift) && !pState.sliding)
        {
            StartNewSlide();
        }

        if (Input.GetKey(KeyCode.LeftShift) && pState.sliding)
        {
            PerformSlide();
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift) && pState.sliding)
        {
            StartCoroutine(EndSlide());
        }
    }

    private void StartNewSlide()
    {
        pState.sliding = true;
        pState.startSliding = true;
        anim.SetTrigger("StartSlide");

        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            isStationarySlide = false;

            if (rb.linearVelocity.x > 0)
            {
                isSlidingRight = true;
                isSlidingLeft = false;
            }
            else
            {
                isSlidingLeft = true;
                isSlidingRight = false;
            }
        }
        else
        {
            isStationarySlide = true;
            isSlidingRight = false;
            isSlidingLeft = false;
        }

        StartCoroutine(Sliding());
    }

    private void PerformSlide()
    {
        normBC2D.enabled = false;
        slideBC2D.enabled = true;

        if (Input.GetKeyDown(KeyCode.Space) && pMovement.Grounded && !isStationarySlide)
        {
            float boostedSpeed = Mathf.Min(Mathf.Abs(rb.linearVelocity.x) + bhopSpeedBoost, maxSlideSpeed);
            float direction = Mathf.Sign(rb.linearVelocity.x);
            rb.linearVelocity = new Vector2(direction * boostedSpeed, pMovement.jumpForce);
            pState.jumping = true;
            pMovement.Grounded = false;
            anim.ResetTrigger("Landed");
            anim.SetTrigger("Jumping");
            StartCoroutine(EndSlide());
            return;
        }

        if (isStationarySlide)
        {
            if (Mathf.Abs(transform.rotation.z) > 0.02f)
            {
                isStationarySlide = false;
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
        }
    }

    private IEnumerator Sliding()
    {
        yield return new WaitForSeconds(0.1f);
        pState.startSliding = false;
    }

    private IEnumerator EndSlide()
    {
        isStationarySlide = false;
        isSlidingRight = false;
        isSlidingLeft = false;

        normBC2D.enabled = true;
        slideBC2D.enabled = false;
        pState.sliding = false;
        pState.startSliding = false;

        yield return null;
    }
}
