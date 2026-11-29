using System.Collections;
using UnityEngine;

public class VictoryController : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField]
    private ScoreController _scoreController;

    [SerializeField]
    private EndGameRankingController _endGameRanking;

    [SerializeField]
    private PlayerShoot _playerShoot;

    [Header("Interface (a sua arte)")]
    [SerializeField]
    private GameObject _bannerObject;      // aviso curto, ex.: "VORAX DERROTADO"

    [SerializeField]
    private GameObject _victoryPanel;      // tela de vitória com o botão Continuar

    [Header("Tempos e bônus")]
    [SerializeField]
    private float _delayBeforeBanner = 2.5f;

    [SerializeField]
    private float _bannerDuration = 3f;

    [SerializeField]
    private int _victoryBonus = 5000;

    public void OnBossDefeated()
    {
        StartCoroutine(VictorySequence());
    }

    private IEnumerator VictorySequence()
    {
        _scoreController.AddScore(_victoryBonus);

        yield return new WaitForSeconds(_delayBeforeBanner);

        if (_playerShoot != null)
        {
            _playerShoot.enabled = false;
        }

        if (_bannerObject != null)
        {
            _bannerObject.SetActive(true);
            yield return new WaitForSeconds(_bannerDuration);
            _bannerObject.SetActive(false);
        }

        if (_victoryPanel != null)
        {
            _victoryPanel.SetActive(true);
        }
        else
        {
            ContinueToRanking();
        }
    }

    // Ligar no botão "Continuar" do painel de vitória
    public void ContinueToRanking()
    {
        if (_victoryPanel != null)
        {
            _victoryPanel.SetActive(false);
        }

        _endGameRanking.Open();
    }
}