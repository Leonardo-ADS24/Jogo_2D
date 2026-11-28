using System.Collections;
using UnityEngine;

public class VictoryController : MonoBehaviour
{
    [SerializeField]
    private GameObject _bannerObject;        // "VORAX DERROTADO"

    [SerializeField]
    private GameObject _victoryPanel;        // painel final com o botão

    [SerializeField]
    private PlayerShoot _playerShoot;

    [SerializeField]
    private SceneController _sceneController;

    [SerializeField]
    private float _delayBeforeBanner = 2.5f;

    [SerializeField]
    private float _bannerDuration = 3f;

    public void OnBossDefeated()
    {
        StartCoroutine(VictorySequence());
    }

    private IEnumerator VictorySequence()
    {
        yield return new WaitForSeconds(_delayBeforeBanner);

        if (_playerShoot != null)
        {
            _playerShoot.enabled = false;
        }

        _bannerObject.SetActive(true);
        yield return new WaitForSeconds(_bannerDuration);
        _bannerObject.SetActive(false);

        _victoryPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        _sceneController.LoadScene("Main Menu");
    }
}