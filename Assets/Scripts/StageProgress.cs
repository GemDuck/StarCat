using UnityEngine;

public static class StageProgress
{
    const string Key = "StarCat.ClearedStages.v1";
    public static bool HasSave => PlayerPrefs.HasKey(Key);
    public static int Cleared => Mathf.Clamp(PlayerPrefs.GetInt(Key, 0), 0, 2);
    public static int Available => Mathf.Min(2, Cleared + 1);

    public static void Begin(string scene)
    {
        if (scene == "Stage1" && !HasSave) Save(0);
    }

    public static void Complete(string scene)
    {
        int stage = scene == "Stage1" ? 1 : scene == "Stage2" ? 2 : 0;
        if (stage == Cleared + 1) Save(stage);
    }

    static void Save(int stage)
    {
        PlayerPrefs.SetInt(Key, stage);
        PlayerPrefs.Save();
    }

    public static void Play(int stage)
    {
        if (stage >= 1 && stage <= Available) GameFlow.Load("Stage" + stage);
    }
}
