using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SettingManager : MonoBehaviour
{
    public static SettingManager Instance { get; private set; }

    [Header("현재 메뉴의 설정 화면 (실행 중 자동 연결)")]
    [SerializeField] Option option;
    [SerializeField] KeyManager keyManager;
    [SerializeField] BGMVolume bgmVolume;
    int menuHandle = -1;

    public int Volume { get; private set; }
    public bool MusicEnabled { get; private set; }
    public bool MasterEnabled { get; private set; }
    public bool EffectsEnabled { get; private set; }
    public bool AmbientEnabled { get; private set; }
    public float MusicLevel => MasterEnabled && MusicEnabled ? Volume / 10f : 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        if (!Instance) new GameObject("SettingManager").AddComponent<SettingManager>();
    }

    void Awake()
    {
        if (Instance && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        LoadSetting();
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        Instance = null;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != GameFlow.Menu) { ApplyAudio(); return; }
        ClearMenu();
        menuHandle = scene.handle;

        foreach (var root in scene.GetRootGameObjects())
        {
            if (!option) option = root.GetComponentInChildren<Option>(true);
            if (!keyManager) keyManager = root.GetComponentInChildren<KeyManager>(true);
            if (!bgmVolume) bgmVolume = root.GetComponentInChildren<BGMVolume>(true);
            if (root.name == "BGM" && !root.GetComponent<BGMBGM>()) root.AddComponent<BGMBGM>();
        }
        if (!option || !keyManager || !bgmVolume)
            Debug.LogError($"메뉴 설정 연결을 확인하세요. Option={option}, KeyManager={keyManager}, BGMVolume={bgmVolume}");
        LoadSetting();
    }

    void OnSceneUnloaded(Scene scene)
    {
        if (scene.handle == menuHandle) ClearMenu();
    }

    void ClearMenu()
    {
        option = null;
        keyManager = null;
        bgmVolume = null;
        menuHandle = -1;
    }

    public void LoadSetting()
    {
        LoadGraphics();
        LoadAudio();
        LoadControl();
    }

    void LoadGraphics()
    {
        if (!option) return;
        option.RestoreDisplay(PlayerPrefs.GetInt("Resolution", 2),
            PlayerPrefs.GetInt("FullScreen", Screen.fullScreen ? 1 : 0) == 1,
            PlayerPrefs.HasKey("Resolution") || PlayerPrefs.HasKey("FullScreen"));
    }

    void LoadAudio()
    {
        Volume = Mathf.Clamp(PlayerPrefs.GetInt("BGMVolume", 6), 0, 10);
        MusicEnabled = PlayerPrefs.GetInt("BGMEnabled", 1) == 1;
        MasterEnabled = PlayerPrefs.GetInt("MasterEnabled", 1) == 1;
        EffectsEnabled = PlayerPrefs.GetInt("EffectsEnabled", 1) == 1;
        AmbientEnabled = PlayerPrefs.GetInt("AmbientEnabled", 1) == 1;
        if (bgmVolume) bgmVolume.RestoreAudio(this);
        ApplyAudio();
    }

    public void SaveChannels(bool master, bool effects, bool ambient)
    {
        PlayerPrefs.SetInt("MasterEnabled", master ? 1 : 0);
        PlayerPrefs.SetInt("EffectsEnabled", effects ? 1 : 0);
        PlayerPrefs.SetInt("AmbientEnabled", ambient ? 1 : 0);
        PlayerPrefs.Save();
        LoadAudio();
    }

    void ApplyAudio()
    {
        AudioListener.volume = MasterEnabled ? 1f : 0f;
        var cutscenes = FindObjectsByType<Cutscene>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var source in FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            bool music = source.GetComponent<BGMBGM>() != null;
            bool mixed = false;
            foreach (var cut in cutscenes)
            {
                if (source == cut.audioSource) music = true;
                if (source == cut.sfxAudioSource) mixed = true;
            }
            if (music) source.volume = MusicLevel;
            source.mute = !MasterEnabled || (music ? !MusicEnabled : !mixed && !EffectsEnabled);
        }
    }

    void LoadControl()
    {
        KeyManager.Load();
        if (keyManager && option) keyManager.RefreshLabels(option.controlPanel);
    }

    public void RequestResetKeys()
    {
        KeyManager.ResetKeys();
        if (keyManager && option) keyManager.RefreshLabels(option.controlPanel);
    }

    public void SaveAudio(int volume, bool enabledMusic)
    {
        PlayerPrefs.SetInt("BGMVolume", Mathf.Clamp(volume, 0, 10));
        PlayerPrefs.SetInt("BGMEnabled", enabledMusic ? 1 : 0);
        PlayerPrefs.Save();
        LoadAudio();
    }

    public void SaveFullscreen(bool full)
    {
        PlayerPrefs.SetInt("FullScreen", full ? 1 : 0);
        PlayerPrefs.Save();
        Screen.fullScreen = full;
    }

    public void SaveResolution(int index)
    {
        PlayerPrefs.SetInt("Resolution", index);
        PlayerPrefs.Save();
        LoadGraphics();
    }
}
