using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement instance;

    private float horizontal;
    private float speed = 15f;
    private float jumpingPower = 21f;
    private bool isFacingRight = true;
    private bool doubleJump;

    private bool canDash = true;
    private bool isDashing;
    private float dashingPower = 80f;
    private float dashingTime = 0.2f;
    private float dashingCooldown = 1f;

    private bool weponChangeNow = false;
    private float weponChangeDelay = 0.1f;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private TrailRenderer tr;

    private PlayerAttack playerAttack;
    public RuntimeAnimatorController[] swap;
    public Wepon mWepon;

    public Transform[] bulletpos;
    

    public bool isfront;

    Animator anim;
    public enum Wepon
    {
        Gun,
        ShotGun
    }

    // Update is called once per frame
    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    private void Start()
    {
        isfront = true;
        playerAttack = GetComponent<PlayerAttack>();
        anim = GetComponent<Animator>();

        mWepon = Wepon.Gun;
        anim.runtimeAnimatorController = swap[0];
        playerAttack.pos = bulletpos[0];
    }
    void Update()
    {
        if (isDashing)
        {
            return;
        }

        if (weponChangeNow)
        {
            weponChangeDelay -= Time.deltaTime;
            if (weponChangeDelay <= 0)
            {
                weponChangeNow = false;
                weponChangeDelay = 0.1f;
            }
        }

        float input = Input.GetAxis("Mouse ScrollWheel");
        if (input > 0 && !weponChangeNow)
        {
            Debug.Log("aaa");
            int weponNumber = (int)mWepon;
            weponNumber++;
            if (weponNumber >= 3)
                weponNumber = 0;
            ChangeWepon((Wepon)weponNumber);
            weponChangeNow = true;
        }


        horizontal = Input.GetAxisRaw("Horizontal");

        if(IsGrounded() && !Input.GetButton("Jump"))
        {
            doubleJump = false;
        }
        
        
        if (Input.GetButtonDown("Jump"))
        {
            if (IsGrounded() || doubleJump)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpingPower);

                doubleJump = !doubleJump;

                anim.SetBool("isJumping", true);
            }
        }
    
        
        if(Input.GetButtonUp("Jump") && rb.velocity.y > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
        }
      
        if(Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            StartCoroutine(Dash());
        }
     
       
        Flip();
        
        if(Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0)
        {
            anim.SetBool("isWalking", true);
        }

        else
            anim.SetBool("isWalking", false);
    }

    private void FixedUpdate()
    {
        if (isDashing)
        {
            return;
        }

        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);

        //RayCast
        if (rb.velocity.y < 0)
        {
            Debug.DrawRay(rb.position, Vector3.down, new Color(0, 1, 0));
            RaycastHit2D rayhit = Physics2D.Raycast(rb.position, Vector3.down, 1);
            if (rayhit.collider != null)
            {
                if (rayhit.distance < 0.5f)
                    anim.SetBool("isJumping", false);
            }
        }

       
    }

    
    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }
    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;

            isfront = !isfront;
        }
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.velocity = new Vector2(transform.localScale.x * dashingPower, 0f);
        tr.emitting = true;
        yield return new WaitForSeconds(dashingTime);
        tr.emitting = false;
        rb.gravityScale = originalGravity;
        isDashing = false;
        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;
    }

    public void ChangeWepon(Wepon wepon)
    {
        mWepon = wepon;
        anim.runtimeAnimatorController = swap[(int)wepon];

        playerAttack.pos = bulletpos[(int)wepon];
    }
}
