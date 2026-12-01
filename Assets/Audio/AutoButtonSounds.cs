using UnityEngine;
using UnityEngine.UI;

public class AutoButtonSounds : MonoBehaviour
{
    [SerializeField]
    private AudioClip _hoverClip;

    [SerializeField]
    private AudioClip _clickClip;

    [SerializeField]
    private AudioClip _backClip;

    [Range(0f, 1f)]
    [SerializeField]
    private float _volume = 0.8f;

    private void Start()
    {
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (button.GetComponent<UiButtonSound>() != null)
            {
                continue;
            }

            string lowerName = button.name.ToLower();
            bool isBack = lowerName.Contains("back") || lowerName.Contains("voltar") || lowerName.Contains("skip") || lowerName.Contains("pular");

            UiButtonSound sound = button.gameObject.AddComponent<UiButtonSound>();
            sound.Setup(_hoverClip, isBack ? _backClip : _clickClip, _volume);
        }
    }
}