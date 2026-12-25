using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class pause : MonoBehaviour
{
    public GameObject pauseUI;
    public string mainMenuSceneName = "MainmenuUI";
    bool paused;

    void Awake()
    {
        var scaler = GetComponentInChildren<CanvasScaler>(true);
        if (scaler)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }
        pauseUI.SetActive(false);
    }

    void Update()
    {
        if (GameFlow.Loading || !GameFlow.Skip) return;
        if (paused) Continue();
        else Pause();
    }

    public void Pause()
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0;
        paused = true;
    }

    public void Continue()
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1;
        paused = false;
    }

    public void Restart() => GameFlow.Load(SceneManager.GetActiveScene().name);
    public void GoGoMainMenu() => GameFlow.Load(mainMenuSceneName);
}
