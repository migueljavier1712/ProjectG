using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [Header("UI de Pausa")]
    public GameObject pausePanel;

    [Header("Referencias Opcionales")]
    public GameOverManager gameOverManager;

    public static bool IsPaused { get; private set; }

    private void Awake()
    {
        IsPaused = false;
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        InputManagerController.OnPause += TogglePause;
    }

    private void OnDisable()
    {
        InputManagerController.OnPause -= TogglePause;
    }

    public void TogglePause()
    {
        if (gameOverManager != null && gameOverManager.gameOverPanel != null && gameOverManager.gameOverPanel.activeSelf)
        {
            return;
        }

        if (IsPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        IsPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        IsPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
