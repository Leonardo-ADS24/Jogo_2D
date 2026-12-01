using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiButtonSound : MonoBehaviour, ISelectHandler, IPointerEnterHandler, IPointerExitHandler
{
    private AudioClip _hoverClip;
    private AudioClip _clickClip;
    private float _volume;
    private Button _button;
    private bool _pointerInside;

    public void Setup(AudioClip hover, AudioClip click, float volume)
    {
        _hoverClip = hover;
        _clickClip = click;
        _volume = volume;
        _button = GetComponent<Button>();
        _button.onClick.AddListener(() => Play(_clickClip));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _pointerInside = true;

        if (_button.interactable)
        {
            Play(_hoverClip);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _pointerInside = false;
    }

    // navegação por teclado ou controle
    public void OnSelect(BaseEventData eventData)
    {
        if (!_pointerInside)
        {
            Play(_hoverClip);
        }
    }

    private void Play(AudioClip clip)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(clip, _volume);
        }
    }
}