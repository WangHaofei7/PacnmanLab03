using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game state")]
    public int score = 0;
    public int lives = 3;
    public int currentLevel = 1;
    public int maxLevel = 3;

    [Header("Timing")]
    public float powerModeDuration = 8f; // 玩家强化持续时间（秒）

    [Header("References")]
    public UIManager uiManager;
    public AudioManager audioManager;

    public bool isPaused = false;
    public bool isGameOver = false;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (uiManager == null) uiManager = FindObjectOfType<UIManager>();
        if (audioManager == null) audioManager = FindObjectOfType<AudioManager>();
        UpdateUI();
    }

    public void AddScore(int v)
    {
        score += v;
        UpdateUI();
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();
        audioManager?.PlaySfx("player_die");
        if (lives <= 0) StartCoroutine(HandleGameOver());
        else StartCoroutine(RespawnPlayer());
    }

    IEnumerator RespawnPlayer()
    {
        isPaused = true;
        uiManager.ShowMessage("Lost a life...");
        yield return new WaitForSeconds(1.0f);
        // respawn logic: reload current scene or move player to spawn
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = Vector3.zero; // 
            var pc = player.GetComponent<PlayerController>();
            if (pc != null) pc.ResetState();
        }
        isPaused = false;
    }

    IEnumerator HandleGameOver()
    {
        isGameOver = true;
        isPaused = true;
        uiManager.ShowGameOver(score);
        yield return null;
    }

    public void WinLevel()
    {
        audioManager?.PlaySfx("level_win");
        if (currentLevel >= maxLevel)
        {
            // 完成所有关卡，显示胜利
            uiManager.ShowWin(score);
            isGameOver = true;
            isPaused = true;
        }
        else
        {
            currentLevel++;
            StartCoroutine(GoToNextLevel());
        }
    }

    IEnumerator GoToNextLevel()
    {
        isPaused = true;
        uiManager.ShowMessage("Level Complete!");
        yield return new WaitForSeconds(1.2f);
        LevelManager.Instance.LoadLevel(currentLevel);
        isPaused = false;
        UpdateUI();
    }

    public void UpdateUI()
    {
        uiManager?.UpdateHUD(score, lives, currentLevel);
    }

    public void RestartGame()
    {
        score = 0;
        lives = 3;
        currentLevel = 1;
        isGameOver = false;
        isPaused = false;
        LevelManager.Instance.LoadLevel(currentLevel);
        UpdateUI();
    }
}
