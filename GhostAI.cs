using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GhostAI : MonoBehaviour
{
    public enum GhostState { Patrol, Chase, Flee, Dead }

    [Header("Movement")]
    public float patrolSpeed = 2.0f;
    public float chaseSpeed = 3.5f;
    public float fleeSpeed = 2.2f;
    Rigidbody2D rb;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    int patrolIndex = 0;

    [Header("Detection")]
    public float chaseRange = 6f;
    public float giveUpRange = 10f;
    public float predictionFactor = 0.6f; // 预测玩家位置的系数

    [Header("Flee")]
    public float fleeTime = 8f;
    float fleeTimer = 0f;

    [Header("References")]
    public Transform player;
    public SpriteRenderer spriteRenderer;

    [HideInInspector] public GhostState currentState = GhostState.Patrol;
    [HideInInspector] public bool isDead = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (player == null)
        {
            var pgo = GameObject.FindGameObjectWithTag("Player");
            if (pgo != null) player = pgo.transform;
        }
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        // 初始状态
        currentState = GhostState.Patrol;
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            // 自动生成默认巡逻点（圈绕自身）
            patrolPoints = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                var go = new GameObject(name + "_patrol_" + i).transform;
                go.position = transform.position + new Vector3(Mathf.Cos(i * Mathf.PI / 2f) * (1.5f + i * 0.5f), Mathf.Sin(i * Mathf.PI / 2f) * (1.5f + i * 0.5f), 0f);
                patrolPoints[i] = go;
            }
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.isPaused || GameManager.Instance.isGameOver)) return;
        StateBehaviour();
    }

    void StateBehaviour()
    {
        if (isDead) { currentState = GhostState.Dead; }

        switch (currentState)
        {
            case GhostState.Patrol:
                Patrol();
                AttemptDetectPlayer();
                break;
            case GhostState.Chase:
                Chase();
                CheckGiveUp();
                break;
            case GhostState.Flee:
                Flee();
                break;
            case GhostState.Dead:
                // 死亡时返回出生点（简单实现）
                rb.linearVelocity = Vector2.zero;
                // 可加入复活计时
                break;
        }
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;
        Transform target = patrolPoints[patrolIndex];
        MoveTowards(target.position, patrolSpeed);
        if (Vector2.Distance(transform.position, target.position) < 0.25f) patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    void AttemptDetectPlayer()
    {
        if (player == null) return;
        float d = Vector2.Distance(transform.position, player.position);
        if (d <= chaseRange)
        {
            currentState = GhostState.Chase;
        }
    }

    void Chase()
    {
        if (player == null) return;
        // 预测式追踪：预测玩家位置（加入玩家速度影响）
        Vector2 predicted = (Vector2)player.position;
        var pc = player.GetComponent<PlayerController>();
        if (pc != null)
        {
            Vector2 playerVel = pc.GetVelocity();
            predicted += playerVel * predictionFactor;
        }
        MoveTowards(predicted, chaseSpeed);
    }

    void CheckGiveUp()
    {
        float d = Vector2.Distance(transform.position, player.position);
        if (d > giveUpRange) currentState = GhostState.Patrol;
    }

    void Flee()
    {
        // 从玩家方向反方向移动
        if (player == null) return;
        Vector2 dir = ((Vector2)transform.position - (Vector2)player.position).normalized;
        Vector2 fleeTarget = (Vector2)transform.position + dir * 3f;
        MoveTowards(fleeTarget, fleeSpeed);
        fleeTimer -= Time.deltaTime;
        if (fleeTimer <= 0f) EndFleeMode();
    }

    void MoveTowards(Vector2 target, float speed)
    {
        Vector2 dir = ((Vector2)target - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * speed;
        // 朝向处理（可用于 sprite 翻转）
        if (spriteRenderer != null)
            spriteRenderer.flipX = dir.x < 0;
    }

    public void SetFleeMode(float duration)
    {
        if (isDead) return;
        currentState = GhostState.Flee;
        fleeTimer = duration;
        // 改变颜色或动画表示逃跑
        if (spriteRenderer != null) spriteRenderer.color = Color.blue;
    }

    public void EndFleeMode()
    {
        if (isDead) return;
        currentState = GhostState.Patrol;
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
    }

    public void Die()
    {
        // 死亡逻辑：隐藏或移动到 spawn 后复活
        isDead = true;
        currentState = GhostState.Dead;
        rb.linearVelocity = Vector2.zero;
        StartCoroutine(RespawnRoutine());
        // 可播放音效
        AudioManager.Instance?.PlaySfx("ghost_eaten");
    }

    IEnumerator RespawnRoutine()
    {
        // 隐藏
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        yield return new WaitForSeconds(3f);
        // 复活到初始位置（或指定 spawn 点）
        transform.position = Vector3.zero; // TODO: 替换为 spawn 点
        isDead = false;
        currentState = GhostState.Patrol;
        if (spriteRenderer != null) spriteRenderer.enabled = true;
    }
}
