using UnityEngine;

[CreateAssetMenu(fileName = "GripGunDataSO", menuName = "Scriptable Objects/GripGunDataSO")]
public class GripGunDataSO : ScriptableObject
{
    //  왼손과 적 중심 사이 거리와 비교
    [SerializeField] private float _chargeDistance;
    // 학습: ⑫에서 Shield.Charge에 넘김
    [SerializeField] private float _chargeAmount;
    // 잡는 순간 오른손 진동
    [SerializeField] private float _grabHapticAmplitude;
    [SerializeField] private float _grabHapticDuration;
    // 흡수하는 순간 왼손 진동
    [SerializeField] private float _absorbHapticAmplitude;
    [SerializeField] private float _absorbHapticDuration;

    public float ChargeDistance => _chargeDistance;
    public float ChargeAmount => _chargeAmount;
    public float GrabHapticAmplitude => _grabHapticAmplitude;
    public float GrabHapticDuration => _grabHapticDuration;
    public float AbsorbHapticAmplitude => _absorbHapticAmplitude;
    public float AbsorbHapticDuration => _absorbHapticDuration;
}