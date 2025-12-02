using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && GameState.Instance.currPhase == GamePhase.PLAYBACK)
        {
            SceneManager.LoadScene("Level Select");
        }
    }
}
