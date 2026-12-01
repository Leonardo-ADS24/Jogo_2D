using System.Collections;
using UnityEngine;

public class MusicTrigger : MonoBehaviour
{
    [SerializeField]
    private AudioClip _music;

    [SerializeField]
    private bool _playOnStart = true;

    [SerializeField]
    private bool _loop = true;

    [SerializeField]
    private float _fadeTime = 1f;

    private void Start()
    {
        if (_playOnStart)
        {
            Play();
        }
    }

    public void Play()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(_music, _fadeTime, _loop);
        }
    }

    public void PlayAfter(float delay)
    {
        StartCoroutine(PlayDelayed(delay));
    }

    public void Stop()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic(_fadeTime);
        }
    }

    private IEnumerator PlayDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);
        Play();
    }
}