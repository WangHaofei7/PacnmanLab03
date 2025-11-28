using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // initial load if needed
    }

    public void LoadLevel(int level)
    {
        // 这里默认使用 scenes 按索引或名字. 请确保 Build Settings 有添加对应场景
        // Scenes should be named "Level1", "Level2", "Level3"
        string sceneName = "Level" + level;
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation ao = SceneManager.LoadSceneAsync(sceneName);
        while (!ao.isDone) yield return null;
        // 场景加载后要重置 GameManager/UI 引用
        GameManager.Instance.uiManager = FindObjectOfType<UIManager>();
        GameManager.Instance.audioManager = FindObjectOfType<AudioManager>();
        GameManager.Instance.UpdateUI();
    }
}
