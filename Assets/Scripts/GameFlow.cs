using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using K = KeyUI.KeyType;

public static class GameFlow
{
    public const string Menu = "MainmenuUI";
    public const string Intro = "cutscene Intro";
    public static readonly string[] Order = {
        Menu, Intro, "Tuto", "cutscene1", "Stage1", "cutscene2", "Stage2", "cutscene3"
    };
    public static bool Loading { get; private set; }
    public static bool Confirm => KeyManager.Pressed(K.Confirm) || KeyManager.Pressed(K.SpecialAction);
    public static bool Skip => KeyManager.Pressed(K.SkipPause);

    public static string Next(string current)
    {
        int index = Array.IndexOf(Order, current);
        return Order[(index + 1) % Order.Length];
    }

    public static void Advance() => Load(Next(SceneManager.GetActiveScene().name));

    public static void Load(string scene)
    {
        if (Loading) return;
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError("Build Profiles에 등록되지 않은 씬: " + scene);
            return;
        }
        Loading = true;
        SettingManager.Instance.StartCoroutine(Transition(scene));
    }

    static IEnumerator Transition(string scene)
    {
        var overlay = new GameObject("Scene fade", typeof(Canvas), typeof(GraphicRaycaster));
        UnityEngine.Object.DontDestroyOnLoad(overlay);
        var canvas = overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        var shade = new GameObject("Shade", typeof(Image)).GetComponent<Image>();
        var rect = shade.rectTransform;
        rect.SetParent(overlay.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        try
        {
            Time.timeScale = 0;
            yield return Fade(shade, 0, 1, .18f);
            var load = SceneManager.LoadSceneAsync(scene);
            if (load != null) yield return load;
            yield return null;
            Time.timeScale = 1;
            yield return Fade(shade, 1, 0, .24f);
        }
        finally
        {
            Time.timeScale = 1;
            UnityEngine.Object.Destroy(overlay);
            Loading = false;
        }
    }

    static IEnumerator Fade(Image image, float from, float to, float duration)
    {
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            image.color = new Color(0, 0, 0, Mathf.SmoothStep(from, to, t / duration));
            yield return null;
        }
        image.color = new Color(0, 0, 0, to);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        Loading = false;
        Time.timeScale = 1;
        SceneManager.sceneLoaded -= Prepare;
        SceneManager.sceneLoaded += Prepare;
    }

    static void Prepare(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Stage1") PlayerMove.isGameOver = false;
    }

    static Font font;
    public static void Hint(string text)
    {
        if (Loading) return;
        if (!font) font = Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Apple SD Gothic Neo","Noto Sans CJK KR","Arial"}, 32);
        float scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        var style = new GUIStyle(GUI.skin.box) {
            font = font, alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Max(11, Mathf.RoundToInt(17 * scale)),
            wordWrap = true
        };
        style.normal.textColor = Color.white;
        float width = Mathf.Min(Screen.width - 12, style.CalcSize(new GUIContent(text)).x + 38 * scale);
        float height = Mathf.Max(40 * scale, style.CalcHeight(new GUIContent(text), width) + 10);
        GUI.Box(new Rect((Screen.width - width) / 2, Screen.height - height - 16 * scale, width, height), text, style);
    }
}
