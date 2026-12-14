using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class Shield : MonoBehaviour
{
    [SerializeField] private InputActionReference _shieldInputAction;
    [SerializeField] private ShieldDataSO _shieldData;
    [SerializeField] private GameObject _energyFiled;
    [SerializeField] private HapticImpulsePlayer _leftContorollerImpulsePlayer;

    public bool IsOpen { get; private set; }
    public float GauageRatio => _currentGauage / _shieldData.MaxGauage;
    public event Action<float> GaugeChanged;
  
    private Collider _blockCollider;
    private float _currentGauage;

    private void Awake()
    {
        CacheComponents();
        Initalize();
    }

    private void OnEnable()
    {
        BindEvents();
    }

    private void OnDisable()
    {
        UnbindEvents();
    }

    private void Update()
    {
        ConsumeGauge();
    }

    private void CacheComponents()
    {
        _blockCollider = GetComponent<Collider>();
    }
    
    // 쉴드 상태 초기화(게이지 최대, 쉴드 접힌상태)
    private void Initalize()
    {
        _currentGauage = _shieldData.MaxGauage;
        SetOpen(false);
    }

    private void BindEvents()
    {
        _shieldInputAction.action.performed += ShieldInputPerformed;
        _shieldInputAction.action.canceled += ShieldInputCanceled;
    }

    private void UnbindEvents()
    {
        _shieldInputAction.action.performed -= ShieldInputPerformed;
        _shieldInputAction.action.canceled -= ShieldInputCanceled;
    }
    
    private void ConsumeGauge()
    {
        if (!IsOpen) return;

        _currentGauage = Mathf.Max(0f, _currentGauage - (_shieldData.ConsumePerSecond * Time.deltaTime) );
        GaugeChanged?.Invoke(GauageRatio);

        if (_currentGauage <= 0f)
        {
            SetOpen(false);
        }
    }

    private void ShieldInputPerformed(InputAction.CallbackContext ctx)
    {
        TryOpen();
    }

    private void ShieldInputCanceled(InputAction.CallbackContext ctx)
    {
        SetOpen(false);
    }
    
    private void TryOpen()
    {
        if (_currentGauage <= 0f) return;
        SetOpen(true);
        _leftContorollerImpulsePlayer.SendHapticImpulse(_shieldData.UseShiledHapticAmplitude,
            _shieldData.UseShiledHapticDuration);
    }

    private void SetOpen(bool isOpen)
    {
        IsOpen = isOpen;
        _blockCollider.enabled = isOpen;
        _energyFiled.SetActive(isOpen);
    }

    public void Block()
    {
        _leftContorollerImpulsePlayer.SendHapticImpulse(_shieldData.BlockHapticAmplitude,
            _shieldData.BlockHapticDuration);
    }

    public void Charge(float amount)
    {
        _currentGauage = Mathf.Min(_shieldData.MaxGauage, _currentGauage + amount);
        GaugeChanged?.Invoke(GauageRatio);
    }
    
}
