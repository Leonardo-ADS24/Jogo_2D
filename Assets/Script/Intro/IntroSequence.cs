using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class IntroSlide
{
    public Sprite Image;

    [TextArea(2, 5)]
    public string Text;

    public float Duration = 7f;
}

public class IntroSequence : MonoBehaviour
{
    [SerializeField]
    private IntroSlide[] _slides;

    [SerializeField]
    private Image _slideImage;

    [SerializeField]
    private TMP_Text _slideText;

    [SerializeField]
    private CanvasGroup _slideGroup;

    [SerializeField]
    private float _fadeTime = 0.8f;

    [SerializeField]
    private float _charsPerSecond = 30f;

    [SerializeField]
    private float _zoomAmount = 0.08f;       // zoom lento na imagem

    [SerializeField]
    private string _nextScene = "Main Menu";

    [Header("Som")]
    [SerializeField]
    private AudioClip _slideSound;           // ex.: sfx_intro_slide (toca a cada nova imagem)

    [Range(0f, 1f)]
    [SerializeField]
    private float _slideSoundVolume = 0.6f;

    private bool _skipAll;

    private IEnumerator Start()
    {
        _slideGroup.alpha = 0f;

        foreach (IntroSlide slide in _slides)
        {
            _slideImage.sprite = slide.Image;
            _slideText.text = slide.Text;
            _slideText.maxVisibleCharacters = 0;
            _slideImage.rectTransform.localScale = Vector3.one;

            PlaySlideSound();

            yield return Fade(0f, 1f);
            yield return ShowSlide(slide);

            if (_skipAll)
            {
                break;
            }

            yield return Fade(1f, 0f);
        }

        SceneManager.LoadScene(_nextScene);
    }

    private void PlaySlideSound()
    {
        if (_slideSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(_slideSound, _slideSoundVolume);
        }
    }

    private IEnumerator ShowSlide(IntroSlide slide)
    {
        float elapsed = 0f;
        bool revealed = false;

        while (elapsed < slide.Duration)
        {
            bool skipPressed =
                (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);

            if (skipPressed)
            {
                _skipAll = true;
                yield break;
            }

            if (InputUtility.AnyKeyPressedThisFrame())
            {
                if (!revealed)
                {
                    revealed = true;      // 1º toque: mostra o texto inteiro
                }
                else
                {
                    yield break;          // 2º toque: próxima tela
                }
            }

            elapsed += Time.deltaTime;

            _slideImage.rectTransform.localScale = Vector3.one * (1f + _zoomAmount * (elapsed / slide.Duration));

            int visible = revealed ? int.MaxValue : Mathf.FloorToInt(elapsed * _charsPerSecond);
            _slideText.maxVisibleCharacters = visible;

            if (visible >= slide.Text.Length)
            {
                revealed = true;
            }

            yield return null;
        }
    }

    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;

        while (elapsed < _fadeTime)
        {
            elapsed += Time.deltaTime;
            _slideGroup.alpha = Mathf.Lerp(from, to, elapsed / _fadeTime);
            yield return null;
        }

        _slideGroup.alpha = to;
    }
}