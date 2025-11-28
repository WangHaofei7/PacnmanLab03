using UnityEngine;

public class Pellet : MonoBehaviour
{
    public int score = 10;
    public AudioClip collectSfx;

    bool collected = false;

    public void Collect()
    {
        if (collected) return;
        collected = true;
        GameManager.Instance?.AddScore(score);
        AudioManager.Instance?.PlaySfx("eat");
        Destroy(gameObject);
        // 检查场上是否还有 pellet/powerpellet，如无则胜利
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
