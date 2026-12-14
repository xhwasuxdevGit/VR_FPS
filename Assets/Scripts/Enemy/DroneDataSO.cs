using UnityEngine;

[CreateAssetMenu(fileName = "DroneDataSO", menuName = "Scriptable Objects/DroneDataSO")]
public class DroneDataSO : ScriptableObject
{
    [SerializeField] private float _moveSpeed;
    
    [SerializeField] private float _warningDuration;
    [SerializeField] private float _projectileSpeed;
    [SerializeField] private float _projectileLifeTime;
    [SerializeField] private int _projectileDamage;

    [SerializeField] private float _chargeTime;
    [SerializeField] private float _disappearTime;
    [SerializeField] private float _sinkSpeed;
    [SerializeField] private float _throwSpeedStandard;
    [SerializeField] private float _throwFlyingTime;
    
    public float MoveSpeed => _moveSpeed;
    public float WarningDuration => _warningDuration;
    public float ProjectileSpeed => _projectileSpeed;
    public float ProjectileLifeTime => _projectileLifeTime;
    public float ChargeTime => _chargeTime;
    public int ProjectileDamage => _projectileDamage;
    public float DisappearTime => _disappearTime;
    public float SinkSpeed => _sinkSpeed;
    public float ThrowSpeedStandard => _throwSpeedStandard;
    public float ThrowFlyingTime => _throwFlyingTime;
}
