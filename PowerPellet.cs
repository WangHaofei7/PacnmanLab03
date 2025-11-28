using UnityEngine;

public class PowerPellet : MonoBehaviour
{
    public int score = 50;
    public float duration = 8f;

    bool collected = false;

    public void Collect()
    {
        if (collected) return;
        collected = true;
        GameManager.Instance?.AddScore(score);
        // 通知 player 开始强化
        var player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        if (player != null) player.StartPowerMode(duration);
        AudioManager.Instance?.PlaySfx("power");
        Destroy(gameObject);
        // 检查是否全部吃完
        if (GameObject.FindGameObjectsWithTag("Pellet").Length == 0 &&
            GameObject.FindGameObjectsWithTag("PowerPellet").Length == 0)
        {
            GameManager.Instance?.WinLevel();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) Collect();
    }
}
