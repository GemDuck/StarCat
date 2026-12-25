using UnityEngine;
using K = KeyUI.KeyType;

public class Timer : MonoBehaviour
{
    public GameObject clearPanel, pausePrefab;
    public float currentTime;
    public new AudioSource audio;
    public AudioClip clearAudio;
    PlayerHealthPointStage1 first;
    PlayerHealthPointStage2 second;
    BerrySpawner berries;
    pause pauseMenu;
    bool finished, cleared;
    float finishedAt;

    void Start()
    {
        clearPanel.SetActive(false);
        first = FindFirstObjectByType<PlayerHealthPointStage1>();
        second = FindFirstObjectByType<PlayerHealthPointStage2>();
        berries = FindFirstObjectByType<BerrySpawner>();
        if (pausePrefab) pauseMenu = Instantiate(pausePrefab).GetComponent<pause>();
        StageProgress.Begin(gameObject.scene.name);
    }

    void Update()
    {
        if (GameFlow.Loading) return;
        if (finished)
        {
            float elapsed = Time.unscaledTime - finishedAt;
            if (elapsed < (cleared ? .4f : 2f)) return;
            if (GameFlow.Skip) GameFlow.Load(GameFlow.Menu);
            else if (cleared && (elapsed >= 2.5f || GameFlow.Confirm)) GameFlow.Advance();
            else if (!cleared && GameFlow.Confirm) GameFlow.Load(GameFlow.Menu);
            return;
        }
        bool failed = (first && first.hp <= 0) || (second && second.hp <= 0) || (berries && berries.Failed);
        if (failed) { Finish(false); return; }
        if (Time.timeScale == 0) return;
        currentTime += Time.deltaTime;
        if (currentTime >= 180f) Finish(true);
    }

    void Finish(bool success)
    {
        finished = true;
        cleared = success;
        finishedAt = Time.unscaledTime;
        if (pauseMenu)
        {
            pauseMenu.Continue();
            pauseMenu.enabled = false;
        }
        if (!success) return;
        StageProgress.Complete(gameObject.scene.name);
        Time.timeScale = 0f;
        if (audio && clearAudio) audio.PlayOneShot(clearAudio);
        clearPanel.SetActive(true);
    }

    void OnGUI()
    {
        if (!cleared || Time.unscaledTime - finishedAt < .4f) return;
        GameFlow.Hint(KeyManager.Label(K.Confirm) + "  다음 장면으로");
    }
}
