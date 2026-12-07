using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Escena de destino")]
    public string nextSceneName = "Boss_Arena";

    private bool isLoading = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isLoading) return;

        if (collision.CompareTag("Player"))
        {
            isLoading = true;

            PlayerPrefs.DeleteKey("CheckpointX");
            PlayerPrefs.DeleteKey("CheckpointY");
            PlayerPrefs.Save();

            SceneManager.LoadScene(nextSceneName);
        }
    }
}
