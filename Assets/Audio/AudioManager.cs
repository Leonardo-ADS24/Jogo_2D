using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField]
    private int _sfxVoices = 12;

    private AudioSource _musicA;
    private AudioSource _musicB;
    private AudioSource _activeMusic;
    private AudioSource[] _sfxSources;
    private int _nextSfx;
    private AudioClip _currentMusic;
    private Coroutine _fadeRoutine;

    // cria o AudioManager automaticamente antes da primeira cena
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance == null)
        {
            new GameObject("AudioManager").AddComponent<AudioManager>();
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _musicA = CreateSource(true);
        _musicB = CreateSource(true);
        _activeMusic = _musicA;

        _sfxSources = new AudioSource[_sfxVoices];
        for (int i = 0; i < _sfxVoices; i++)
        {
            _sfxSources[i] = CreateSource(false);
        }
    }

    private AudioSource CreateSource(bool loop)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        return source;
    }

    public void PlaySfx(AudioClip clip, float volume = 1f, float pitchVariation = 0f)
    {
        if (clip == null)
        {
            return;
        }

        AudioSource source = null;

        for (int i = 0; i < _sfxSources.Length; i++)
        {
            if (!_sfxSources[i].isPlaying)
            {
                source = _sfxSources[i];
                break;
            }
        }

        if (source == null)   // todas ocupadas: reaproveita a mais antiga
        {
            source = _sfxSources[_nextSfx];
            _nextSfx = (_nextSfx + 1) % _sfxSources.Length;
        }

        source.clip = clip;
        source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        source.volume = Mathf.Clamp01(volume) * GameSettings.SfxVolume;
        source.Play();
    }

    public void PlayMusic(AudioClip clip, float fadeTime = 1f, bool loop = true)
    {
        if (clip == null)
        {
            return;
        }

        if (_currentMusic == clip && _activeMusic.isPlaying)
        {
            return;
        }

        _currentMusic = clip;

        AudioSource from = _activeMusic;
        AudioSource to = (_activeMusic == _musicA) ? _musicB : _musicA;

        to.clip = clip;
        to.loop = loop;
        to.volume = 0f;
        to.Play();
        _activeMusic = to;

        if (_fadeRoutine != null)
        {
            StopCoroutine(_fadeRoutine);
        }
        _fadeRoutine = StartCoroutine(Crossfade(from, to, fadeTime));
    }

    public void StopMusic(float fadeTime = 1f)
    {
        _currentMusic = null;

        if (_fadeRoutine != null)
        {
            StopCoroutine(_fadeRoutine);
        }
        _fadeRoutine = StartCoroutine(Crossfade(_activeMusic, null, fadeTime));
    }

    // chamado quando o volume é alterado nas configurações
    public void ApplyVolumes()
    {
        if (_activeMusic != null && _activeMusic.isPlaying)
        {
            _activeMusic.volume = GameSettings.MusicVolume;
        }
    }

    private IEnumerator Crossfade(AudioSource from, AudioSource to, float time)
    {
        AudioSource other = (from == _musicA) ? _musicB : _musicA;
        if (to == null && other.isPlaying)
        {
            other.Stop();
        }

        float fromStart = from.volume;
        float elapsed = 0f;

        while (elapsed < time)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / time);
            from.volume = Mathf.Lerp(fromStart, 0f, t);

            if (to != null)
            {
                to.volume = Mathf.Lerp(0f, GameSettings.MusicVolume, t);
            }

            yield return null;
        }

        from.Stop();
        from.volume = 0f;

        if (to != null)
        {
            to.volume = GameSettings.MusicVolume;
        }
    }
}