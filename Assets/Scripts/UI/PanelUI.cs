using UnityEngine;

public class PanelUI : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private GameObject _startPanel;
    [SerializeField] private GameObject _guidePanel1;
    [SerializeField] private GameObject _guidePanel2;
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private GameObject _clearText;
    [SerializeField] private GameObject _gameOverText;

    private void OnEnable()
    {
        BindEvents();
    }

    private void OnDisable()
    {
        UnbindEvents();
    }

    // target이 null이면 모든 패널을 끈다 (플레이 중)
    public void ShowPanel(GameObject target)
    {
        _startPanel.SetActive(_startPanel == target);
        _guidePanel1.SetActive(_guidePanel1 == target);
        _guidePanel2.SetActive(_guidePanel2 == target);
        _resultPanel.SetActive(_resultPanel == target);
    }

    private void ShowResult(bool isClear)
    {
        _clearText.SetActive(isClear);
        _gameOverText.SetActive(!isClear);
        ShowPanel(_resultPanel);
    }

    // 패널 사이 이동은 버튼이 ShowPanel을 직접 부르고, 여기서는 게임 상태에 따른 표시만 한다
    private void GameStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.Ready:
                ShowPanel(_startPanel);
                break;
            case GameState.OnPlay:
                ShowPanel(null);
                break;
            case GameState.Clear:
                ShowResult(true);
                break;
            case GameState.Defeat:
                ShowResult(false);
                break;
        }
    }

    private void BindEvents()
    {
        _gameManager.GameStateChanged += GameStateChanged;
    }

    private void UnbindEvents()
    {
        _gameManager.GameStateChanged -= GameStateChanged;
    }
}
