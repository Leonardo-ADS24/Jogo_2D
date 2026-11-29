using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [SerializeField]
    private Slider _volumeSlider;

    [SerializeField]
    private Toggle _fullscreenToggle;

    private void OnEnable()
    {
        _volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        _fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
    }

    public void OnVolumeChanged(float value)
    {
        GameSettings.MasterVolume = value;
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