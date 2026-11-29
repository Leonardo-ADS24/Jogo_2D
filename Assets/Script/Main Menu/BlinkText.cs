using TMPro;
using UnityEngine;

public class BlinkText : MonoBehaviour
{
    [SerializeField]
    private float _speed = 3f;

    [Range(0f, 1f)]
    [SerializeField]
    private float _minAlpha = 0.2f;

    private TMP_Text _text;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        float wave = (Mathf.Sin(Time.unscaledTime * _speed) + 1f) / 2f;
        _text.alpha = Mathf.Lerp(_minAlpha, 1f, wave);
    }
}