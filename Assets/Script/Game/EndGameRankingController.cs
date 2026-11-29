using TMPro;
using UnityEngine;

public class EndGameRankingController : MonoBehaviour
{
    [SerializeField]
    private ScoreController _scoreController;

    [SerializeField]
    private SceneController _sceneController;

    [Header("Painel 'Novo recorde'")]
    [SerializeField]
    private GameObject _nameEntryPanel;

    [SerializeField]
    private TMP_InputField _nameInput;

    [SerializeField]
    private TMP_Text _scoreText;

    // Chamar quando a partida terminar (morte ou vitória)
    public void Open()
    {
        int score = _scoreController.Score;
        GameSession.LastScore = score;
        GameSession.LastRankPosition = -1;

        if (RankingManager.IsHighScore(score))
        {
            _scoreText.text = $"PONTUAÇÃO: {score}";
            _nameEntryPanel.SetActive(true);
            _nameInput.Select();
            _nameInput.ActivateInputField();
        }
        else
        {
            GoToMenu(false);
        }
    }

    // Botão CONFIRMAR
    public void Confirm()
    {
        GameSession.LastRankPosition = RankingManager.AddScore(_nameInput.text, GameSession.LastScore);
        GoToMenu(true);
    }

    // Botão PULAR (não salva)
    public void Skip()
    {
        GoToMenu(false);
    }

    private void GoToMenu(bool showRanking)
    {
        GameSession.SkipTitle = true;
        GameSession.ShowRankingOnMenu = showRanking;
        _sceneController.LoadScene("Main Menu");
    }
}