using UnityEngine;

public class SfxPlayer : MonoBehaviour
{
    [SerializeField]
    private AudioClip _clip;

    [Range(0f, 1f)]
    [SerializeField]
    private float _volume = 1f;

    [SerializeField]
    private float _pitchVariation = 0f;

    [SerializeField]
    private bool _playOnStart;

    [SerializeField]
    private bool _playOnEnable;

    private void Start()
    {
        if (_playOnStart)
        {
            Play();
        }
    }

    private void OnEnable()
    {
        if (_playOnEnable)
        {
            Play();
        }
    }

    public void Play()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(_clip, _volume, _pitchVariation);
        }
    }
}