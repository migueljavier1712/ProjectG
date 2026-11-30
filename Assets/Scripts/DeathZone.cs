using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{
    public GameOverManager gameOverManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (gameOverManager != null)
            {
                gameOverManager.ShowGameOver();
            }
            else
            { 
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}

