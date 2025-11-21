using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    // used to check if a given side of the player is touching the ground
    [Serializable]
    public class GroundCheck
    {
        [SerializeField] private Transform[] checks;

        // calculates the average y value of all transforms in the check
        public float AverageHeight()
        {
            float result = 0;
            foreach(Transform t in checks)
            {
                result += t.position.y;
            }

            return result / checks.Length;
        }

        // determines whether ANY of the transforms in the check are touching the ground
        public bool OverlapsGround()
        {
            LayerMask groundLayer = LayerMask.GetMask("Bounds");
            foreach (Transform t in checks)
            {
                if (Physics2D.OverlapCircle(t.position, 0.05f, groundLayer) != null) return true;
            }
            return false;
        }
    }

    [Header("References")]
    [SerializeField] private GroundCheck[] groundChecks; 
    private Rigidbody2D rb;

    [Header("Inputs")]
    [SerializeField] private InputAction move;
    [SerializeField] private InputAction jump;

    [Header("Config")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;

    private float jumpCooldown = 0.1f;
    private float jumpCooldownTimer = 0;

    private Vector3 spawnPos;

    public bool isGrounded = false;

    private void OnEnable()
    {
        move.Enable();
        jump.Enable();
    }

    private void OnDisable()
    {
        move.Disable();
        jump.Disable();
    }

    private void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        spawnPos = transform.position;
    }

    private void Update()
    {
        HandleMoveInput();
        HandleJumpInput();

        isGrounded = IsGrounded();
    }

    private void HandleMoveInput()
    {
        float moveInput = move.ReadValue<float>() * moveSpeed * Time.deltaTime;
        transform.position = new Vector3(transform.position.x + moveInput, transform.position.y, transform.position.z);
    }

    private void HandleJumpInput()
    {
        jumpCooldownTimer -= Time.deltaTime;
        if (jumpCooldownTimer > 0) return;

        float jumpInput = jump.ReadValue<float>();
        if (jumpInput > 0)
        {
            
            if (IsGrounded()) Jump();
        }

    }

    private bool IsGrounded()
    {
        // first, find whichever check is lowest
        int lowestCheckIndex = 0;
        for (int i = 1; i < groundChecks.Length; i++)
        {
            if (groundChecks[i].AverageHeight() < groundChecks[lowestCheckIndex].AverageHeight()) lowestCheckIndex = i;
        }

        // return whether lowest ground check point is touching the ground currently
        return groundChecks[lowestCheckIndex].OverlapsGround();
    }

    private void Jump()
    {
        jumpCooldownTimer = jumpCooldown;
        rb.AddForce(Vector2.up * jumpForce);
    }

    private void Die()
    {
        transform.position = spawnPos;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Danger"))
        {
            Die();
        }
    }
}
