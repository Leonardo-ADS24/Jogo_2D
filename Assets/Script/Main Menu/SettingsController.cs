using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [SerializeField]
    private Slider _volumeSlider;

    [SerializeField]
    private Slider _musicSlider;

    [SerializeField]
    private Slider _sfxSlider;

    [SerializeField]
    private Toggle _fullscreenToggle;

    private void OnEnable()
    {
        _volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        _musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        _sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
        _fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
    }

    public void OnVolumeChanged(float value)
    {
        GameSettings.MasterVolume = value;
    }

    public void OnMusicVolumeChanged(float value)
    {
        GameSettings.MusicVolume = value;
    }

    public void OnSfxVolumeChanged(float value)
    {
        GameSettings.SfxVolume = value;
    }

    public void OnFullscreenChanged(bool value)
    {
        GameSettings.Fullscreen = value;
    }

    public void ResetRanking()
    {
        RankingManager.Clear();
    }
}