using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    public Text scoreText;
    public Text livesText;
    public Text levelText;
    public Text messageText;

    [Header("Panels")]
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public GameObject startMenuPanel;
    public GameObject tutorialPanel;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    void Start()
    {
        HideAllMenus();
    }

    public void UpdateHUD(int score, int lives, int level)
    {
        if (scoreText) scoreText.text = $"Score: {score}";
        if (livesText) livesText.text = $"Lives: {lives}";
        if (levelText) levelText.text = $"Level: {level}";
    }

    public void ShowMessage(string msg, float duration = 1.0f)
    {
        if (messageText == null) return;
        StopAllCoroutines();
        StartCoroutine(ShowMessageRoutine(msg, duration));
    }

    IEnumerator ShowMessageRoutine(string msg, float duration)
    {
        messageText.text = msg;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        messageText.gameObject.SetActive(false);
    }

    public void ShowGameOver(int finalScore)
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
        // 可显示分数
    }

    public void ShowWin(int finalScore)
    {
        if (winPanel) winPanel.SetActive(true);
        // 可显示分数
    }

    public void ShowStartMenu()
    {
        HideAllMenus();
        if (startMenuPanel) startMenuPanel.SetActive(true);
    }

    public void ShowTutorial()
    {
        HideAllMenus();
        if (tutorialPanel) tutorialPanel.SetActive(true);
    }

    public void HideAllMenus()
    {
        if (startMenuPanel) startMenuPanel.SetActive(false);
        if (tutorialPanel) tutorialPanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);
    }
}
