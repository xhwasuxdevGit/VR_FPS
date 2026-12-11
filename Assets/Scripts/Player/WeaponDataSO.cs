using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDataSO", menuName = "Scriptable Objects/WeaponData")]
public class WeaponDataSO : ScriptableObject
{
    [SerializeField] private float _fireInterval;
    [SerializeField] private float _bulletSpeed;
    [SerializeField] private float _bulletLifeTime;
    [SerializeField] private float _hapticAmplitude;
    [SerializeField] private float _hapticDuration;
    
    public float FireInterval => _fireInterval;
    public float BulletSpeed => _bulletSpeed;
    public float BulletLifeTime => _bulletLifeTime;
    public float HapticAmplitude => _hapticAmplitude;
    public float HapticDuration => _hapticDuration;

}
