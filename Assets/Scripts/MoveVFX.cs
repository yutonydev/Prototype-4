using UnityEngine;

public class MoveVFX : MonoBehaviour
{
    [Header("Glow References")]
    [SerializeField] private Material leftGlowMat;
    [SerializeField] private Material leftGlowParticlesMat;
    [SerializeField] private Material rightGlowMat;
    [SerializeField] private Material rightGlowParticlesMat;

    [Header("Jump References")]
    [SerializeField] private GameObject jumpEffect;
    [SerializeField] private Transform jumpEffectSpawnPoint;

    [Header("Config")]
    [SerializeField] private float moveGlowTime; // how fast the glow effect turns on/off

    // timers
    private float leftGlowTimer = 0;
    private float rightGlowTimer = 0;

    public void SpawnJumpEffect()
    {
        Instantiate(jumpEffect, jumpEffectSpawnPoint);
    }

    public void UpdateMoveVFX(float moveInput)
    {
        // add to respective timer while moving in that direction
        leftGlowTimer += (moveInput < 0) ? Time.deltaTime : -Time.deltaTime;
        rightGlowTimer += (moveInput > 0) ? Time.deltaTime : -Time.deltaTime;

        // clamp timers between 0 and moveGlowTime (max)
        leftGlowTimer = Mathf.Clamp(leftGlowTimer, 0, moveGlowTime);
        rightGlowTimer = Mathf.Clamp(rightGlowTimer, 0, moveGlowTime);

        // set strength of material
        float leftStrength = EaseOutSin(leftGlowTimer / moveGlowTime);
        float rightStrength = EaseOutSin(rightGlowTimer / moveGlowTime);
        leftGlowMat.SetFloat( "_Strength", leftStrength);
        leftGlowParticlesMat.SetFloat("_Strength", leftStrength);
        rightGlowMat.SetFloat("_Strength", rightStrength);
        rightGlowParticlesMat.SetFloat("_Strength", rightStrength);
    }

    private float EaseOutSin(float x) {
        return -(Mathf.Cos(Mathf.PI * x) - 1) / 2;
    }
}