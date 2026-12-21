using UnityEditorInternal.VersionControl;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class DeathScreenManager : MonoBehaviour
{
    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        Hook(root, "RespawnButton", Respawn);
        Hook(root, "QuitButton", Quit);
        FindAnyObjectByType<Shooting>().enabled = false;
    }

    void Hook(VisualElement root, string buttonName, System.Action action)
    {
        var button = root.Q<Button>(buttonName);
        if (button == null)
        {
            Debug.LogWarning("Death Screen: no button named" + buttonName);
            return;
        }
        button.clicked += action;
    }
    void Respawn()
    {
        Time.timeScale = 1f; //unpause before reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    void Quit()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; //does nothing in the editor
#else
Application.Quit();
#endif
    }
}

