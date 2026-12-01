using UnityEngine;

public class CharacterSfx : MonoBehaviour
{
    [SerializeField]
    private AudioClip _hitClip;

    [SerializeField]
    private AudioClip _deathClip;

    [Range(0f, 1f)]
    [SerializeField]
    private float _hitVolume = 0.7f;

    [Range(0f, 1f)]
    [SerializeField]
    private float _deathVolume = 1f;

    [SerializeField]
    private float _pitchVariation = 0.08f;

    public void PlayHit()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(_hitClip, _hitVolume, _pitchVariation);
        }
    }

    public void PlayDeath()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(_deathClip, _deathVolume, _pitchVariation);
        }
    }
}