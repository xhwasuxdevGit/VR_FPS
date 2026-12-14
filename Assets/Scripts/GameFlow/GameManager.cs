using UnityEngine;

public class GameManager : MonoBehaviour
{
    private enum GameState
    {
        OnPlay,
        Clear,
        Defeat
    }
    
    [SerializeField] private PlayerHP _playerHP;
    [SerializeField] private WaveManager _waveManager;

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
        _waveManager.AllWavesCleared += AllWavesCleared;
    }

    private void UnBindEvents()
    {
        _playerHP.HPZero -= PlayerHPZero;
        _waveManager.AllWavesCleared -= AllWavesCleared;
    }

    private void PlayerHPZero()
    {
        // 게임 클리어 날아온 탄환에 맞고 패배하는 경우 거르기
        if (_currentState != GameState.OnPlay) return;
        ChangeState(GameState.Defeat);
    }

    private void ChangeState(GameState newState)
    {
        _currentState = newState;

        switch (newState)
        {
            case GameState.OnPlay:
                _waveManager.StartWaves();
                break;
            case GameState.Defeat:
                _waveManager.StopWaves();
                break;
        }
        
        Debug.Log($"[GameManager] 게임 상태: {_currentState}");
    }

    private void AllWavesCleared()
    {
        ChangeState(GameState.Clear);
    }
}
