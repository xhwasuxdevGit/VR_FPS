using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputModeSwitcher : MonoBehaviour
{
    private const string CombatMapName = "Combat";
    private const string PanelMapName = "Panel";
    
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private InputActionAsset _gameInput;
    [SerializeField] private GameObject _panelRayInteractor;
    
    private InputActionMap _combatMap;
    private InputActionMap _panelMap;

    private void Awake()
    {
        _combatMap = _gameInput.FindActionMap(CombatMapName, true);
        _panelMap = _gameInput.FindActionMap(PanelMapName, true);
    }

    private void OnEnable()
    {
        BindEvents();
    }

    private void OnDisable()
    {
        UnbindEvents();
    }

    private void BindEvents()
    {
        _gameManager.GameStateChanged += GameStateChanged;
    }

    private void UnbindEvents()
    {
        _gameManager.GameStateChanged -= GameStateChanged;
    }
    
    private void GameStateChanged(GameState state)
    {
        SetInputMode(state == GameState.OnPlay);
    }
    
    private void SetInputMode(bool isPlaying)
    {
        if (isPlaying)
        {
            _combatMap.Enable();
            _panelMap.Enable();
        }
        else
        {
          _combatMap.Disable();
          _panelMap.Enable();
        }
        
        _panelRayInteractor.SetActive(!isPlaying);
    }
}
