using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void OnStartGame()
    {
        UIManager.Instance.HideAllMenus();
        GameManager.Instance.RestartGame();
        LevelManager.Instance.LoadLevel(GameManager.Instance.currentLevel);
    }

    public void OnShowTutorial()
    {
        UIManager.Instance.ShowTutorial();
    }

    public void OnQuit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void OnResume()
    {
        GameManager.Instance.isPaused = false;
        UIManager.Instance.HideAllMenus();
    }

    public void OnRestartLevel()
    {
        LevelManager.Instance.LoadLevel(GameManager.Instance.currentLevel);
    }
}
