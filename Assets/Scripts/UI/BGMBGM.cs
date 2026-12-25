using UnityEngine;

public class BGMBGM : MonoBehaviour
{
    void Start() => RefreshVolume();

    public void RefreshVolume()
    {
        if (SettingManager.Instance && TryGetComponent(out AudioSource source))
            source.volume = SettingManager.Instance.MusicLevel;
    }
}
