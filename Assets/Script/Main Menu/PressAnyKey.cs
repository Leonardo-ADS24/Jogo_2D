using UnityEngine;
using UnityEngine.Events;

public class PressAnyKey : MonoBehaviour
{
    public UnityEvent OnPressed;

    [SerializeField]
    private float _minDelay = 0.5f;    // evita pular sem querer

    private float _timer;
    private bool _done;

    private void OnEnable()
    {
        _timer = 0f;
        _done = false;
    }

    private void Update()
    {
        if (_done)
        {
            return;
        }

        _timer += Time.unscaledDeltaTime;

        if (_timer >= _minDelay && InputUtility.AnyKeyPressedThisFrame())
        {
            _done = true;
            OnPressed.Invoke();
        }
    }
}