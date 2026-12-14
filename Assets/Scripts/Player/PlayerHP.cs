using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class PlayerHP : MonoBehaviour
{
    [SerializeField] private PlayerHPDataSO _hpData;
    [SerializeField] private HapticImpulsePlayer _leftControllerImpulsePlayer;
    [SerializeField] private HapticImpulsePlayer _rightControllerImpulsePlayer;

    public event Action<int> HPChanged;
    public event Action HPZero;
    public int CurrentHP { get; private set; }

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        CurrentHP = _hpData.MaxHP;
    }

    public void TakeDamage(int damage)
    {
        if (CurrentHP <= 0) return;
        
        // HP가 음수로 내려가지 않게 방지
        CurrentHP = Mathf.Max(0, CurrentHP - damage);
        HPChanged?.Invoke(CurrentHP);
        if (CurrentHP == 0)
        {
            HPZero?.Invoke();
        }
        ApplyDamageHaptic();
        Debug.Log($"[PlayerHP] 대미지 입음, 남은체력: {CurrentHP}");
    }

    private void ApplyDamageHaptic()
    {
        _leftControllerImpulsePlayer.SendHapticImpulse(_hpData.DamageHapticAmplitude,  _hpData.DamageHapticDuration);
        _rightControllerImpulsePlayer.SendHapticImpulse(_hpData.DamageHapticAmplitude,  _hpData.DamageHapticDuration);
    }
}
