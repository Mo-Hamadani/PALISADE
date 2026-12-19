using UnityEngine;
using UnityEngine.SceneManagement;
public class DeathScreenManager : MonoBehaviour
{
    [SerializeField] private GameObject deathScreen;

    public void ShowDeathScreen()
    {
        deathScreen.SetActive(true);
        Time.timeScale = 0f; //pauses the game
        Cursor.lockState = CursorLockMode.None; //frees the mouse for use
        Cursor.visible = true;
    }

    public void Respawn()
    {
        Time.timeScale = 1f; //unpause before reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; //does nothing in the editor
#else
Application.Quit();
#endif
    }
}

