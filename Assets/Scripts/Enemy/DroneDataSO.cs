using UnityEngine;

[CreateAssetMenu(fileName = "DroneDataSO", menuName = "Scriptable Objects/DroneDataSO")]
public class DroneDataSO : ScriptableObject
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _warningDuration;
    [SerializeField] private float _fireInterval;
    [SerializeField] private float _projectileSpeed;
    [SerializeField] private float _projectileLifeTime;
    
    public float MoveSpeed => _moveSpeed;
    public float WarningDuration => _warningDuration;
    public float FireInterval => _fireInterval;
    public float ProjectileSpeed => _projectileSpeed;
    public float ProjectileLifeTime => _projectileLifeTime;
}
