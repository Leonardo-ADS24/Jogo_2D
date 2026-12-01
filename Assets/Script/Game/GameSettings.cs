using UnityEngine;

public static class GameSettings
{
    private const string VolumeKey = "master_volume";
    private const string MusicKey = "music_volume";
    private const string SfxKey = "sfx_volume";
    private const string FullscreenKey = "fullscreen";

    public static float MasterVolume
    {
        get { return PlayerPrefs.GetFloat(VolumeKey, 1f); }
        set
        {
            PlayerPrefs.SetFloat(VolumeKey, value);
            AudioListener.volume = value;
            PlayerPrefs.Save();
        }
    }

    public static float MusicVolume
    {
        get { return PlayerPrefs.GetFloat(MusicKey, 0.7f); }
        set
        {
            PlayerPrefs.SetFloat(MusicKey, value);
            PlayerPrefs.Save();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ApplyVolumes();
            }
        }
    }

    public static float SfxVolume
    {
        get { return PlayerPrefs.GetFloat(SfxKey, 1f); }
        set
        {
            PlayerPrefs.SetFloat(SfxKey, value);
            PlayerPrefs.Save();
        }
    }

    public static bool Fullscreen
    {
        get { return PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1; }
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            Screen.fullScreen = value;
            PlayerPrefs.Save();
        }
    }

    // aplica as configurações salvas assim que o jogo abre
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedSettings()
    {
        AudioListener.volume = MasterVolume;
        Screen.fullScreen = Fullscreen;
    }
}