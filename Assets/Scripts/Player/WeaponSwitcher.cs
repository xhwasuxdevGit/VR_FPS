using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] private InputActionReference _selectWeaponInputAction;
    [SerializeField] private GameObject _handGun;
    [SerializeField] private GameObject _gripGun;
    [SerializeField, Range(0f, 1f)] private float _stickTiltValue = 0.7f;
    [SerializeField] private HapticImpulsePlayer _rightControllerImpulsePlayer;
    // 무기가 바뀐 순간 오른손 진동. 그립건 잡기 진동과 같은 값으로 시작
    [SerializeField, Range(0f, 1f)] private float _switchHapticAmplitude = 0.3f;
    [SerializeField] private float _switchHapticDuration = 0.1f;

    private void Awake()
    {
        SetGripGunEquipped(false);
    }

    private void OnEnable()
    {
        BindEvents();
    }

    private void OnDisable()
    {
        UnbindEvents();
    }
    
    private void SetGripGunEquipped(bool isEquipped)
    {
        _handGun.SetActive(!isEquipped);
        _gripGun.SetActive(isEquipped);
    }

    private void SwitchWeapon(bool useGripGun)
    {
        // performed는 스틱 값이 바뀔 때마다 불리므로, 이미 든 무기면 진동 없이 무시
        if (_gripGun.activeSelf == useGripGun) return;

        SetGripGunEquipped(useGripGun);
        _rightControllerImpulsePlayer.SendHapticImpulse(_switchHapticAmplitude, _switchHapticDuration);
    }

    private void SelectWeaponInputPerformed(InputAction.CallbackContext ctx)
    {
       
        float stickY = ctx.ReadValue<Vector2>().y;
        
        if (stickY >= _stickTiltValue) { SwitchWeapon(false); }
        if (stickY <= -_stickTiltValue) { SwitchWeapon(true); }
    }
    
    private void BindEvents()
    {
        _selectWeaponInputAction.action.performed += SelectWeaponInputPerformed;
    }

    private void UnbindEvents()
    {
        _selectWeaponInputAction.action.performed -= SelectWeaponInputPerformed;
    }
}
