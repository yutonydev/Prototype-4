using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        if (GameState.Instance != null && GameState.Instance.HasStartedRecording)
        {
            SceneManager.LoadScene("Level Select");
        }
        else
        {
            Debug.Log("You must complete a recording to reach the level select!");
        }
    }
}
