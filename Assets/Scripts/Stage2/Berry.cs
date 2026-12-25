using UnityEngine;

public class Berry : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 2.5f;          // 떨어지는 속도
    public float gameOverY = -4.5f;      // 게임오버 기준 Y 좌표

    private bool isGameOver = false;

    private int currentBerryIndex = 0; // 현재 베리 인덱스

    public Sprite[] berrys = new Sprite[5];

    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isGameOver) return;

        transform.Translate(Vector2.down * speed * Time.deltaTime);

        if (transform.position.y <= gameOverY)
        {
            TriggerGameOver();
        }
        switch (currentBerryIndex)
        {
            case 0:
                spriteRenderer.sprite = berrys[0];
                break;
            case 1:
                spriteRenderer.sprite = berrys[1];
                break;
            case 2:
                spriteRenderer.sprite = berrys[2];
                break;
            case 3:
                spriteRenderer.sprite = berrys[3];
                break;
            case 4:
                spriteRenderer.sprite = berrys[4];
                break;


        }
    }

    // 플레이어와 충돌(먹었을 때) 처리
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        currentBerryIndex++;
    }

    private void TriggerGameOver()
    {
        isGameOver = true;
        Debug.Log("필수 오브젝트를 놓쳤습니다! Game Over!");

        PlayerMove player = FindAnyObjectByType<PlayerMove>();
        if (player != null)
        {
            player.SendMessage("Die", SendMessageOptions.DontRequireReceiver);
        }

        EnemySpawnerStage2[] spawners = FindObjectsByType<EnemySpawnerStage2>(FindObjectsSortMode.None);
        foreach (EnemySpawnerStage2 spawner in spawners)
        {
            spawner.GameOver();
        }

        BerrySpawner[] waveSpawners = FindObjectsByType<BerrySpawner>(FindObjectsSortMode.None);
        foreach (BerrySpawner waveSpawner in waveSpawners)
        {
            waveSpawner.GameOver();
        }

        WaveMove[] waves = FindObjectsByType<WaveMove>(FindObjectsSortMode.None);
        foreach (WaveMove wave in waves)
        {
            wave.GameOver();
        }
    }

    public void GameOver()
    {
        BroadcastMessage("GameOver");
    }
}
