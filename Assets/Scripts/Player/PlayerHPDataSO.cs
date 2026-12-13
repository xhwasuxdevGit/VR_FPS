using UnityEngine;

[CreateAssetMenu(fileName = "PlayerHPDataSO", menuName = "Scriptable Objects/PlayerHPDataSO")]
public class PlayerHPDataSO : ScriptableObject
{
    [SerializeField] private int _maxHP;
    [SerializeField] private float _damageHapticAmplitude;
    [SerializeField] private float _damageHapticDuration;
    
    public int MaxHP => _maxHP;
    public float DamageHapticAmplitude => _damageHapticAmplitude;
    public float DamageHapticDuration => _damageHapticDuration;

}
