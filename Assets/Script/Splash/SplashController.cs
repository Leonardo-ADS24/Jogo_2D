using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashController : MonoBehaviour
{
    [SerializeField]
    private CanvasGroup _logoGroup;

    [SerializeField]
    private float _fadeInTime = 1f;

    [SerializeField]
    private float _holdTime = 2f;

    [SerializeField]
    private float _fadeOutTime = 1f;

    [SerializeField]
    private string _nextScene = "Intro";

    private IEnumerator Start()
    {
        _logoGroup.alpha = 0f;

        yield return Fade(0f, 1f, _fadeInTime);
        yield return new WaitForSeconds(_holdTime);
        yield return Fade(1f, 0f, _fadeOutTime);

        SceneManager.LoadScene(_nextScene);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            _logoGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        _logoGroup.alpha = to;
    }
}