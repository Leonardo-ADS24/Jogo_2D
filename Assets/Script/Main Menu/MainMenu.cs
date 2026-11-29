using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    private SceneController _sceneController;

    [Header("Painéis")]
    [SerializeField]
    private GameObject _titlePanel;

    [SerializeField]
    private GameObject _menuPanel;

    [SerializeField]
    private GameObject _rankingPanel;

    [SerializeField]
    private GameObject _settingsPanel;

    [Header("Primeiro item selecionado em cada painel (teclado e controle)")]
    [SerializeField]
    private GameObject _firstMenuButton;

    [SerializeField]
    private GameObject _firstRankingButton;

    [SerializeField]
    private GameObject _firstSettingsControl;

    [SerializeField]
    private RankingUI _rankingUI;

    private void Start()
    {
        if (GameSession.ShowRankingOnMenu)
        {
            GameSession.ShowRankingOnMenu = false;
            ShowRanking();
        }
        else if (GameSession.SkipTitle)
        {
            ShowMenu();
        }
        else
        {
            ShowTitle();
        }
    }

    public void ShowTitle()
    {
        SetPanel(_titlePanel, null);
    }

    public void ShowMenu()
    {
        GameSession.SkipTitle = true;
        SetPanel(_menuPanel, _firstMenuButton);
    }

    public void ShowRanking()
    {
        _rankingUI.Refresh();
        SetPanel(_rankingPanel, _firstRankingButton);
    }

    public void ShowSettings()
    {
        SetPanel(_settingsPanel, _firstSettingsControl);
    }

    public void Play()
    {
        _sceneController.LoadScene("Game");
    }

    public void Exit()
    {
        Application.Quit();
    }

    private void SetPanel(GameObject panel, GameObject firstSelected)
    {
        _titlePanel.SetActive(panel == _titlePanel);
        _menuPanel.SetActive(panel == _menuPanel);
        _rankingPanel.SetActive(panel == _rankingPanel);
        _settingsPanel.SetActive(panel == _settingsPanel);

        StartCoroutine(SelectNextFrame(firstSelected));
    }

    private IEnumerator SelectNextFrame(GameObject target)
    {
        EventSystem.current.SetSelectedGameObject(null);
        yield return null;

        if (target != null)
        {
            EventSystem.current.SetSelectedGameObject(target);
        }
    }
}