using UnityEngine;

[CreateAssetMenu(fileName = "HPVignetteDataSO", menuName = "Scriptable Objects/HPVignetteDataSO")]
public class HPVignetteDataSO : ScriptableObject
{
    [SerializeField] private float[] _intensityByHP;
    [SerializeField] private float _pulsePeriod;
    [SerializeField] private float _pulseMinIntensity;
    [SerializeField] private float _hitFadeDuration;

    public float PulsePeriod => _pulsePeriod;
    public float PulseMinIntensity => _pulseMinIntensity;
    public float HitFadeDuration => _hitFadeDuration;

    public float GetIntensity(int currentHP)
    {
        // 배열을 직렬화로 내보내면 배열안 값을 외부에서 변경할 수 있으므로 조회가 끝난 Intensity값으로 돌려준다
        return _intensityByHP[currentHP - 1];
    }
}
