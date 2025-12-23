using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;

public class DragoMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    float dirX;
    private Animator anim;
    private SpriteRenderer sprite;
    private BoxCollider2D coll;

    [SerializeField] private float movspeed = 7f;
    [SerializeField] private float jumpforce = 10f;
    [SerializeField] private LayerMask jumpableGround;
    [SerializeField] private AudioSource JumpSound;
    private enum MoveMentState { idle, running, jumping, falling };
   

    // Start is called before the first frame update
    private  void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    private void Update()
    {
         dirX = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(dirX * movspeed, rb.velocity.y);


        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            JumpSound.Play();
            rb.velocity = new Vector2(rb.velocity.x, jumpforce) ;
        }

        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        MoveMentState state = MoveMentState.idle;

        if (dirX > 0f)
        {
            state = MoveMentState.running;
            sprite.flipX = false;
        }
        else if (dirX < 0f)
        {
            state = MoveMentState.running;
            sprite.flipX = true;
        }
        else
        {
            state = MoveMentState.idle;
        }

        if (rb.velocity.y > 0.1f)
        {
            state = MoveMentState.jumping;
        }
        else if (rb.velocity.y < -0.1f)
        {
            state = MoveMentState.falling;
        }

        //if (Input.GetMouseButtonDown(0))
        //{
        //    anim.SetInteger("state", (int)MoveMentState.running);            
        //}
        //else if (Input.GetMouseButtonDown(1))
        //{
        //    anim.SetInteger("state", (int)MoveMentState.jumping);    
        //}
        anim.SetInteger("state", (int)state);
    }



    private bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
    }
}
