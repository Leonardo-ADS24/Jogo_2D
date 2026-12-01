using UnityEngine;
using TMPro;

public class HordeTimerUI : MonoBehaviour
{
    [SerializeField]
    private Color _normalColor = Color.white;

    [SerializeField]
    private Color _warningColor = Color.red;

    [SerializeField]
    private float _warningSeconds = 10f;

    [SerializeField]
    private AudioClip _tickClip;

    private int _lastTickSecond = -1;

    private TMP_Text _timerText;

    private void Awake()
    {
        _timerText = GetComponent<TMP_Text>();
    }

    public void UpdateTime(HordeTimer timer)
    {
        int total = Mathf.CeilToInt(timer.TimeRemaining);
        int minutes = total / 60;
        int seconds = total % 60;

        _timerText.text = $"{minutes:00}:{seconds:00}";
        _timerText.color = timer.TimeRemaining <= _warningSeconds ? _warningColor : _normalColor;

        if (timer.TimeRemaining > 0f && timer.TimeRemaining <= _warningSeconds && total != _lastTickSecond)
        {
            _lastTickSecond = total;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(_tickClip, 0.7f);
            }
        }
    }
}