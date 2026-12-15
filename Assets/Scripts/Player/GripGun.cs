using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class GripGun : MonoBehaviour
{
    [SerializeField] private NearFarInteractor _nearFarInteractor;
    [SerializeField] private GripGunDataSO _gripGunData;
    [SerializeField] private Transform _leftHand;
    [SerializeField] private Shield _shield;
    [SerializeField] private HapticImpulsePlayer _rightControllerImpulsePlayer;
    [SerializeField] private HapticImpulsePlayer _leftControllerImpulsePlayer;

    private ChargeDrone _heldDrone;

    private void OnEnable()
    {
        BindEvents();
    }

    private void Update()
    {
        TryChargeEnergy();
    }

    private void OnDisable()
    {
        UnbindEvents();
        ReleaseDrone(false);
    }

    private void BindEvents()
    {
        _nearFarInteractor.selectEntered.AddListener(SelectEntered);
        _nearFarInteractor.selectExited.AddListener(SelectExited);
    }

    private void UnbindEvents()
    {
        _nearFarInteractor.selectEntered.RemoveListener(SelectEntered);
        _nearFarInteractor.selectExited.RemoveListener(SelectExited);
    }

    private void ReleaseDrone(bool canThrow)
    {
        if (_heldDrone == null) return;
        
        _heldDrone.Release(canThrow);
        _heldDrone = null;
    }

    private void TryChargeEnergy()
    {
        if (_heldDrone == null) return;
        
        float distance = Vector3.Distance(_leftHand.position, _heldDrone.Center);
        if (distance > _gripGunData.ChargeDistance) return;
        
        ChargeEnergy();
    }
    private void ChargeEnergy()
    {
        ChargeDrone drone = _heldDrone;
        _heldDrone = null;
        drone.ChargeEnergy();
        _shield.Charge(_gripGunData.ChargeAmount);
        _leftControllerImpulsePlayer.SendHapticImpulse(_gripGunData.AbsorbHapticAmplitude, _gripGunData.AbsorbHapticDuration);
    }

    private void SelectEntered(SelectEnterEventArgs args)
    {
        _heldDrone = args.interactableObject.transform.GetComponent<ChargeDrone>();
        _heldDrone.Grab();
        _rightControllerImpulsePlayer.SendHapticImpulse(_gripGunData.GrabHapticAmplitude, _gripGunData.GrabHapticDuration);
    }

    private void SelectExited(SelectExitEventArgs args)
    {
        ReleaseDrone(isActiveAndEnabled);
    }
}
