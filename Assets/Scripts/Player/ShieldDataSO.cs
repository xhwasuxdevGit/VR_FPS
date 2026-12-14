using UnityEngine;

[CreateAssetMenu(fileName = "ShieldDataSO", menuName = "Scriptable Objects/ShieldDataSO")]
public class ShieldDataSO : ScriptableObject
{
    [SerializeField] private float _maxGauage;
    [SerializeField] private float _consumePerSecond;
    [SerializeField] private float _useShiledHapticAmplitude;
    [SerializeField] private float _useShiledHapticDuration;
    [SerializeField] private float _blockHapticAmplitude;
    [SerializeField] private float _blockHapticDuration;
    
    public float MaxGauage => _maxGauage;
    public float ConsumePerSecond => _consumePerSecond;
    public float UseShiledHapticAmplitude => _useShiledHapticAmplitude;
    public float UseShiledHapticDuration => _useShiledHapticDuration;
    public float BlockHapticAmplitude => _blockHapticAmplitude;
    public float BlockHapticDuration => _blockHapticDuration;
}
