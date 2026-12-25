using UnityEngine;
using UnityEngine.UI;

public class BGMVolume : MonoBehaviour
{
    public Image[] volumenemo;
    public Color fillColor = Color.black;
    public Color emptyColor = Color.white;
    public int currentVolume = 6;

    public GameObject volumepanel;
    public Toggle BGMtoggle;

    public Toggle masterToggle, effectsToggle, ambientToggle;
    bool connected;

    public void RestoreAudio(SettingManager settings)
    {
        if (!connected)
        {
            masterToggle.onValueChanged.AddListener(value => settings.SaveChannels(value, settings.EffectsEnabled, settings.AmbientEnabled));
            effectsToggle.onValueChanged.AddListener(value => settings.SaveChannels(settings.MasterEnabled, value, settings.AmbientEnabled));
            ambientToggle.onValueChanged.AddListener(value => settings.SaveChannels(settings.MasterEnabled, settings.EffectsEnabled, value));
            connected = true;
        }
        currentVolume = settings.Volume;
        bool on = settings.MasterEnabled;
        masterToggle.SetIsOnWithoutNotify(on);
        BGMtoggle.SetIsOnWithoutNotify(on && settings.MusicEnabled);
        effectsToggle.SetIsOnWithoutNotify(on && settings.EffectsEnabled);
        ambientToggle.SetIsOnWithoutNotify(on && settings.AmbientEnabled);
        BGMtoggle.interactable = effectsToggle.interactable = ambientToggle.interactable = on;
        volumepanel.SetActive(on && settings.MusicEnabled);
        VolumeNemo();
    }

    public void SetVolume(int volume)
    {
        SettingManager.Instance.SaveAudio(volume, SettingManager.Instance.MusicEnabled);
    }

    private void VolumeNemo()
    {
        for (int i = 0; i < volumenemo.Length; i++)
        {
            if (i < currentVolume)
            {
                volumenemo[i].color = fillColor;
            }
            else
            {
                volumenemo[i].color = emptyColor;
            }
        }
    }

    public void ToggleVolume()
    {
        SettingManager.Instance.SaveAudio(currentVolume, BGMtoggle.isOn);
    }
}
