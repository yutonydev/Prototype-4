using System;
using UnityEngine;

public enum GamePhase
{
    PLANNING,
    RECORDING,
    PLAYBACK
}

public class GameState : MonoBehaviour
{
    // singleton structure. available from anywhere
    public static GameState Instance { get; private set; }

    public GamePhase currPhase;

    public bool HasStartedRecording { get; private set; } 
    public event Action<GamePhase> OnPhaseChange;

    public float recordingTime;
    public float recordingTimer = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

        } else
        {
            Destroy(gameObject);
        }

        currPhase = GamePhase.PLANNING;
    }

    public void SwitchPhase(GamePhase toPhase)
    {
        if (currPhase != toPhase)
        {
            currPhase = toPhase;
            Debug.Log($"Current Phase: {currPhase}");
            OnPhaseChange?.Invoke(toPhase);
        }
    }

    public void StartRecording()
    {
        currPhase = GamePhase.RECORDING;
        HasStartedRecording = true;

        recordingTimer = recordingTime;
        SwitchPhase(GamePhase.RECORDING);

        OnPhaseChange?.Invoke(currPhase);
    }

    public void StartPlayback()
    {
        SwitchPhase(GamePhase.PLAYBACK);
    }

    public void StopPlayback()
    {
        SwitchPhase(GamePhase.PLANNING);
    }

    private void Update()
    {
        if (currPhase == GamePhase.RECORDING)
        {
            recordingTimer -= Time.deltaTime;
            if (recordingTimer <= 0)
            {
                StartPlayback();
            }
        }
    }
}
