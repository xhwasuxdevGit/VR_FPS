using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class HandGun : MonoBehaviour
{ 
    [SerializeField] private InputActionReference _useWeaponInputAction;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private Transform _muzzle;
    [SerializeField] private WeaponDataSO _handGunData;
    [SerializeField] private HapticImpulsePlayer _rightControllerImpulsePlayer;
    [SerializeField] private Shield _shield;
    
    private float _nextFireTime;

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
        _useWeaponInputAction.action.performed += UseWeaponInputPerformed;
    }

    private void UnbindEvents()
    { 
        _useWeaponInputAction.action.performed -= UseWeaponInputPerformed;
    }
  
    private void UseWeaponInputPerformed(InputAction.CallbackContext ctx)
    { 
        TryFire();
    }

    private void TryFire()
    {
        if (!CanFire()) return;

        _nextFireTime = Time.time + _handGunData.FireInterval;
        Fire();
    }
    
    private bool CanFire()
    {
        if (_shield.IsOpen) return false;
        
        return Time.time >= _nextFireTime;
    }

    private void Fire()
    {
        Bullet bullet = Instantiate(_bulletPrefab, _muzzle.position, _muzzle.rotation);
        bullet.Launch(_handGunData.BulletSpeed, _handGunData.BulletLifeTime);
        _rightControllerImpulsePlayer.SendHapticImpulse(_handGunData.HapticAmplitude, _handGunData.HapticDuration);
    }
    
}
