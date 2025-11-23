using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI startStopButton;
    [SerializeField] private TextMeshProUGUI timer;

    private void Start()
    {
        GameState.Instance.OnPhaseChange += PhaseChange;
    }

    private void PhaseChange(GamePhase phase)
    {
        switch (phase)
        {
            case GamePhase.PLANNING:
                startStopButton.text = "Start Recording";
                break;
            case GamePhase.RECORDING:
                startStopButton.text = "Stop Recording";
                break;
            case GamePhase.PLAYBACK:
                startStopButton.text = "Stop Playback";
                break;
        }
    }

    private void Update()
    {
        if (GameState.Instance.currPhase == GamePhase.RECORDING)
        {
            timer.text = Mathf.Ceil(GameState.Instance.recordingTimer).ToString();
        } else
        {
            timer.text = "";
        }
    }

    public void StartStopPressed()
    {
        switch (GameState.Instance.currPhase)
        {
            case GamePhase.PLANNING:
                GameState.Instance.StartRecording();
                break;
            case GamePhase.RECORDING:
                GameState.Instance.StartPlayback();
                break;
            case GamePhase.PLAYBACK:
                GameState.Instance.StopPlayback();
                break;
        }
    }
}
