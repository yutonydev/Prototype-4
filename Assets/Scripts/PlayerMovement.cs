using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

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
    [SerializeField] private MoveVFX moveVFX;

    [Header("Inputs")]
    [SerializeField] private InputAction move;
    [SerializeField] private InputAction jump;
    private List<float> moveRecording;
    private List<float> jumpRecording;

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

        moveRecording = new List<float>();
        jumpRecording = new List<float>();

        GameState.Instance.OnPhaseChange += PhaseChange;
    }

    private void Update()
    {

        float moveInput = move.ReadValue<float>();
        float jumpInput = jump.ReadValue<float>();

        if (GameState.Instance.currPhase == GamePhase.RECORDING)
        {
            moveRecording.Add(moveInput);
            jumpRecording.Add(jumpInput);
            moveVFX.UpdateMoveVFX(moveInput);
            if (jumpInput > 0 && IsGrounded()) moveVFX.SpawnJumpEffect();
        }
        else if (GameState.Instance.currPhase == GamePhase.PLANNING)
        {
            HandleMoveInput(moveInput);
            HandleJumpInput(jumpInput);
            moveVFX.UpdateMoveVFX(moveInput);
            if (jumpInput > 0 && IsGrounded()) moveVFX.SpawnJumpEffect();
        }
    }

    private void PhaseChange(GamePhase phase)
    {
        switch (GameState.Instance.currPhase)
        {
            case GamePhase.PLANNING:
                StopAllCoroutines();
                ResetPosition();
                break;
            case GamePhase.RECORDING:
                StopAllCoroutines();
                ResetPosition();
                moveRecording.Clear();
                jumpRecording.Clear();
                break;
            case GamePhase.PLAYBACK:
                StartCoroutine(PlaybackMovement());
                break;
        }

    }

    private IEnumerator PlaybackMovement()
    {
        int pIndex = 0;
        int endIndex = Math.Min(moveRecording.Count, jumpRecording.Count); // safety. also, calculate once instead of having two conditionals
        while (pIndex < endIndex)
        {
            HandleMoveInput(moveRecording[pIndex]);
            HandleJumpInput(jumpRecording[pIndex]);

            moveVFX.UpdateMoveVFX(moveRecording[pIndex]);
            if (jumpRecording[pIndex] > 0) moveVFX.SpawnJumpEffect();

            pIndex++;
            yield return null;
        }
        GameState.Instance.StopPlayback();
    }

    private void HandleMoveInput(float rawMoveInput)
    {
        float moveAmount = rawMoveInput * moveSpeed * Time.deltaTime;
        transform.position = new Vector3(transform.position.x + moveAmount, transform.position.y, transform.position.z);
    }

    private void HandleJumpInput(float rawJumpInput)
    {
        jumpCooldownTimer -= Time.deltaTime;
        if (jumpCooldownTimer > 0) return;

        if (rawJumpInput > 0)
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
        moveVFX.SpawnJumpEffect();
    }

    private void Die()
    {
        //transform.position = spawnPos;
    }

    private void ResetPosition()
    {
        transform.position = spawnPos;
        transform.rotation = Quaternion.identity;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Danger"))
        {
            Die();
        }
    }
}
