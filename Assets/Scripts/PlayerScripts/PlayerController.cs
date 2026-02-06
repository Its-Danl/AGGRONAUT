using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Input")]
    private float moveInput;
    private float turnInput;
    private float jumpInput;

    [Header("Vars")]
    private bool isFlipped = false;
    private bool canJump = false;
    private Vector3 playerVelocity;
    private bool isGrounded = false;
    private bool isMoving = false;

    private int _lives = 3; // internal value
    private int maxLives = 5;

    public int lives //C# property accessors
    {
        get => _lives;
        set
        {
            if (value < 0)
            {
                // die
                return;
            }

            if (value > maxLives)
            {
                _lives = maxLives;
            }
            else
            {
                _lives = value;
            }

            Debug.Log("Life pickup collected:" + _lives);
        }
    }


    [Header("Refs")]
    private CharacterController _ctrl;
    private Animator _anim;

    [Header("Movement Settings")]
    public float moveSpeed = 15f;
    public float gravity = -10f;
    public float jumpHeight = 5f;
    public float jumpPower = 5f;

    [Header("AnimationSprites")]
    public SpriteRenderer sr_Idle;
    public SpriteRenderer sr_Run;
    public SpriteRenderer sr_Jump;
    public SpriteRenderer sr_Fall;
    public SpriteRenderer sr_Attack;


    [Header("Constants")]
    public LayerMask terrainLayer;

    private void Start()
    {
        _ctrl = GetComponent<CharacterController>();
        _anim = GetComponent<Animator>();
    }
    private void Update()
    {
        InputManagement();
        GroundMovement();
        FlipSprite();
        CheckIsGrounded();


        //animation
        _anim.SetFloat("moveInput", Mathf.Abs(turnInput));
        _anim.SetBool("isGrounded", isGrounded);
        _anim.SetFloat("yVel", _ctrl.velocity.y);
    }

    // Movement logic
    private void GroundMovement()
    {
        RequestJump();
        Vector3 move = new Vector3(turnInput, 0, moveInput);
        playerVelocity.y += gravity * Time.deltaTime; // Gravity
        _ctrl.Move((move * moveSpeed + Vector3.up * playerVelocity.y) * Time.deltaTime); // Apply move with gravity
    }
    private void RequestJump()
    {
        if (jumpInput > 0 && canJump)
        {
            Jump();
        }
    }

    private void Jump()
    {
        _anim.SetTrigger("Jump");
        canJump = false;
        playerVelocity.y = Mathf.Sqrt(jumpHeight * -jumpPower * gravity);
    }

    private bool CheckIsGrounded()
    { 
        if (_ctrl.isGrounded) 
        {
            isGrounded = true;
            playerVelocity.y = 0f; // Prevents fast falling when walking off edges
            canJump = true; // Reset jumps
        }
        else { isGrounded = false; }
            return _ctrl.isGrounded; 
    }
    // Sprite Visuals
    private void FlipSprite()
    {
        // Turn sprite
        if (turnInput != 0 && turnInput < 0)
        {
            if (!isFlipped)
            {
                transform.Rotate(0f, 180f, 0f);
                isFlipped = true;
            }
        }
        else if (turnInput != 0 && turnInput > 0)
        {
            if (isFlipped)
            {
                transform.Rotate(0f, 180f, 0f);
                isFlipped = false;
            }
        }
    }

    // Input logic
    private void InputManagement()
    {
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
        jumpInput = Input.GetAxis("Jump");
    }


}
