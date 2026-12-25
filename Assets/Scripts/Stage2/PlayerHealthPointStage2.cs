using UnityEngine;
using System.Collections; 
using UnityEngine.UI;

public class PlayerHealthPointStage2 : MonoBehaviour
{
    [Header("Health Settings")]
    public float hp = 3.0f;
    public float damage1 = 1.0f;

    [Header("Invincibility Settings")]
    public float invincibilityTime = 1.0f; // 데미지 후 무적 시간
    public float blinkInterval = 0.1f;    // 깜빡이는 속도
    

    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;

    [Header("UI Elements")]
    public GameObject gameOverPanel;
    public GameObject gameOverBlackPanel;

    public GameObject HPManager;

    private SpriteRenderer blackSprite;

    [Header("Animation")]
    public Animator animator;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameOverPanel.SetActive(false);

        blackSprite = gameOverBlackPanel.GetComponent<SpriteRenderer>();

        animator = GetComponent<Animator>();

    }

    private void OnTriggerEnter2D(Collider2D collision) // 충돌
    {
        
        if (hp > 0 && collision.CompareTag("Enemy") && !isInvincible)
        {
            TakeDamage();
            HPManager.GetComponent<HP>().TakeDamage(1);
        }
    }

    void TakeDamage()
    {
        hp -= damage1;
        Debug.Log("Player HealthPoint: " + hp);

        if (hp <= 0)
        {
            Die();
        }
        else
        {
            // 피격 상태
            StartCoroutine(OnDamageRoutine());
        }
    }

    IEnumerator OnDamageRoutine()
    {
        isInvincible = true;

        float timer = 0f;
        while (timer < invincibilityTime)
        {
            SetAlpha(0.2f);
            yield return new WaitForSeconds(blinkInterval);

            SetAlpha(1.0f);
            yield return new WaitForSeconds(blinkInterval);

            timer += blinkInterval * 2f;
        }

        SetAlpha(1.0f);
        isInvincible = false;
    }

    void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }

    public void MissedBerry()
    {
        if (hp <= 0) return;
        hp = 0;
        StopAllCoroutines();
        SetAlpha(1);
        Die();
    }

    void Die()
    {
        Debug.Log("Game Over!");
        animator.SetBool("Die", true);  

        GetComponent<Stage2PlayerMove>().enabled = false;

        EnemySpawnerStage2[] spawners = FindObjectsByType<EnemySpawnerStage2>(FindObjectsSortMode.None);
        foreach (EnemySpawnerStage2 spawner in spawners)
        {
            spawner.GameOver();
        }

        WaveMove[] waves = FindObjectsByType<WaveMove>(FindObjectsSortMode.None);
        foreach (WaveMove wave in waves)
        {
            wave.GameOver();
        }

        StartCoroutine(GameOverPanel());
    }


    IEnumerator GameOverPanel()
    {
        yield return new WaitForSeconds(2);
        gameOverPanel.SetActive(true);
        StartCoroutine(FadeIn(2.0f));
    }

    IEnumerator FadeIn(float duration)
    {
        float elapsedTime = 0f;
        Color color = blackSprite.color;

        while (elapsedTime < duration)
        {
            float alpha = elapsedTime / duration;

            color.a = alpha;
            blackSprite.color = color;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        color.a = 1f;
        blackSprite.color = color;
    }
}
