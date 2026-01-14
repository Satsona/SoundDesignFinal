using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 15f;
    public float airMoveSpeed = 8f;

    [Header("Jump Settings")]
    public float jumpForce = 15f;
    public float fallMultiplier = 4f;
    public float lowJumpMultiplier = 1.2f;

    [Header("State")]
    public bool isGrounded = false;
    public bool isOnWall = false;
    public bool hasWallJumped = false;

    private bool onWood = false;
    private bool onSand = false;

    [Header("Sound")]
    public AudioSource waterSound;
    public AudioSource woodFootstepSound;
    public AudioSource sandFootstepSound;
    public AudioSource jumpSound;


    private Rigidbody2D rb;
    private Vector2 movement;
    private float defaultGravityScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultGravityScale = rb.gravityScale;
    }

    void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        movement = new Vector2(horizontalInput, 0f);

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && (isGrounded || isOnWall))
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        // Movement
        float currentMoveSpeed = isGrounded ? moveSpeed : airMoveSpeed;
        rb.linearVelocity = new Vector2(movement.x * currentMoveSpeed, rb.linearVelocity.y);

        // Better jump feel
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetKey(KeyCode.Space) && !Input.GetKey(KeyCode.W))
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }

        HandleFootstepSounds();
    }

    void Jump()
    {
        // Stop footstep sounds when jumping
        if (woodFootstepSound.isPlaying)
            woodFootstepSound.Stop();

        if (sandFootstepSound.isPlaying)
            sandFootstepSound.Stop();

        // Play jump sound ONCE
        if (jumpSound != null)
            jumpSound.Play();

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        hasWallJumped = false;
        isGrounded = false;
    }

    void HandleFootstepSounds()
    {
        bool isWalking = isGrounded && Mathf.Abs(movement.x) > 0.1f;

        if (isWalking)
        {
            if (onWood)
            {
                if (!woodFootstepSound.isPlaying)
                    woodFootstepSound.Play();

                if (sandFootstepSound.isPlaying)
                    sandFootstepSound.Stop();
            }
            else if (onSand)
            {
                if (!sandFootstepSound.isPlaying)
                    sandFootstepSound.Play();

                if (woodFootstepSound.isPlaying)
                    woodFootstepSound.Stop();
            }
        }
        else
        {
            if (woodFootstepSound.isPlaying)
                woodFootstepSound.Stop();

            if (sandFootstepSound.isPlaying)
                sandFootstepSound.Stop();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
            hasWallJumped = false;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            if (waterSound != null)
                waterSound.Play();
        }

        if (other.CompareTag("Wood"))
        {
            onWood = true;
            onSand = false;
        }

        if (other.CompareTag("Sand"))
        {
            onSand = true;
            onWood = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Wood"))
        {
            onWood = false;
            if (woodFootstepSound.isPlaying)
                woodFootstepSound.Stop();
        }

        if (other.CompareTag("Sand"))
        {
            onSand = false;
            if (sandFootstepSound.isPlaying)
                sandFootstepSound.Stop();
        }
    }
}
