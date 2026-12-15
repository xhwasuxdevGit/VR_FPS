using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerHP _playerHP;
    [SerializeField] private WaveManager _waveManager;
    
    public event Action<GameState> GameStateChanged;
    
    private GameState _currentState;
    private static bool _isRestarting;
    
    private void OnEnable()
    {
        BindEvents();
    }

    private void Start()
    {
        bool isRestart = _isRestarting;
        _isRestarting = false;
        ChangeState(isRestart ? GameState.OnPlay : GameState.Ready);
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
        
        GameStateChanged?.Invoke(_currentState);
        Debug.Log($"[GameManager] 게임 상태: {_currentState}");
    }

    private void AllWavesCleared()
    {
        ChangeState(GameState.Clear);
    }

    public void StartGame()
    {
        if (_currentState != GameState.Ready) return;
        ChangeState(GameState.OnPlay);
    }

    public void RestartGame()
    {
        _isRestarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
