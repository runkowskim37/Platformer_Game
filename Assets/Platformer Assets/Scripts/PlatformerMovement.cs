using UnityEngine;

public class PlatformerMovement : MonoBehaviour
{


    private float moveDir = 0;
    private Rigidbody2D rb;
    private bool isGrounded = false;
    private Animator animator;
    private SpriteRenderer sprite;
    private Vector3 spawnLocation;
    private bool gettingKnockback = false;
    private bool onPlatform = false;

    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public GameObject sfxPlayer;
    public GameObject BoopNoise;
    public GameObject JumpSound;
    public float knockbackForce = 10f;
    //public GameObject FastEnemyHurt; I've been working on this since like 5pm and I only now realized I could just. Make the normal enemy have a fast speed
    // and call it a fast enemy instead of making a whole new type. i may be stupid
    public LayerMask platformLayer;


       void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
    }


    void Update()
    {
        
        if(Input.GetKey(KeyCode.A)) moveDir = -1;
        if(Input.GetKey(KeyCode.D)) moveDir = 1;

        if(
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) ||
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))
        ) moveDir = 0;

        if(!gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        if(rb.linearVelocity.x < 0) sprite.flipX = true;
        else if(rb.linearVelocity.x > 0) sprite.flipX = false;


        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("isJumping", !isGrounded);

        if(isGrounded || onPlatform) animator.SetBool("isJumping", false);
        else animator.SetBool("isJumping", true);

       // //No idea why but this line of code somehow 
       // stops the player character from being in jump anim on platforms.
       // SPECIFICALLY this 1 line of code. I spent 3 hours trying to diagnose the problem on my original game
       // and all I had to do was disable this one FREAKING line of code

        if(Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if(transform.position.y < -10f)
        {
            transform.position = spawnLocation;
        }

    }


    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);

        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);

        if(onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if(isGrounded) gettingKnockback = false;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Coin"))
        {

            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
            jumpForce += 0.15f; moveSpeed += 0.15f;
        } 
        
        else if(collision.gameObject.CompareTag("Enemy") && isGrounded)
        {

            gettingKnockback = true;
            jumpForce -= 0.005f; moveSpeed -= 0.005f;
            if(collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
            } else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
            }

        }
        
        if(collision.gameObject.CompareTag("Enemy"))
        {

            GameObject temp = Instantiate(BoopNoise, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
        }
           // else if(collision.gameObject.CompareTag("FastEnemy") && (!isGrounded || onPlatform)) // idk why this isn't working it's LITERALLY the same thing
            //{
             //   GameObject temp = Instantiate(FastEnemyHurt, transform.position, Quaternion.identity);
             //   Destroy(temp, 1.0f); // but then again my intellisense is broken so everything is an error. lmao
             //   Destroy(collision.gameObject); // sucks 2 suck
           //}
    }
}
