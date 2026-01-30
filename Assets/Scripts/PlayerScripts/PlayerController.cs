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

    [Header("Refs")]
    private CharacterController ctrl;

    [Header("Movement Settings")]
    public float moveSpeed = 1f;
    public float gravity = -10f;
    public float jumpHeight = 1f;
    public float jumpPower = 1f;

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
        ctrl = GetComponent<CharacterController>();
    }
    private void Update()
    {
        InputManagement();
        GroundMovement();
        FlipSprite();
        CheckIsGrounded();
    }

    // Movement logic
    private void GroundMovement()
    {
        RequestJump();
        Vector3 move = new Vector3(turnInput, 0, moveInput);
        playerVelocity.y += gravity * Time.deltaTime; // Gravity
        ctrl.Move((move * moveSpeed + Vector3.up * playerVelocity.y) * Time.deltaTime); // Apply move with gravity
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
        canJump = false;
        playerVelocity.y = Mathf.Sqrt(jumpHeight * -jumpPower * gravity);
    }

    private bool CheckIsGrounded()
    { 
        if (ctrl.isGrounded) 
        {
            playerVelocity.y = 0f; // Prevents fast falling when walking off edges
            canJump = true; // Reset jumps
        }
        return ctrl.isGrounded; 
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

    private void EnableAnimation(string animation)
    {
        Transform childTrans = transform.Find(animation);
        if (childTrans != null)
        {
            GameObject child = childTrans.gameObject;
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
