using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform groundCheck;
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
            LayerMask groundLayer = LayerMask.GetMask("Bounds");
            bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.05f, groundLayer) != null;

            if (isGrounded) Jump();
        }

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
