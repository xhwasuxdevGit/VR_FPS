using UnityEngine;

public class GameManager : MonoBehaviour
{
    private enum GameState
    {
        OnPlay,
        Defeat
    }
    
    [SerializeField] private PlayerHP _playerHP;

    private GameState _currentState;

    private void OnEnable()
    {
        BindEvents();
    }

    private void Start()
    {
        ChangeState(GameState.OnPlay);
    }

    private void OnDisable()
    {
        UnBindEvents();
    }

    private void BindEvents()
    {
        _playerHP.HPZero += PlayerHPZero;
    }

    private void UnBindEvents()
    {
        _playerHP.HPZero -= PlayerHPZero;
    }

    private void PlayerHPZero()
    {
        ChangeState(GameState.Defeat);
    }

    private void ChangeState(GameState newState)
    {
        _currentState = newState;
        
        Debug.Log($"[GameManager] 게임 상태: {_currentState}");
    }
}
