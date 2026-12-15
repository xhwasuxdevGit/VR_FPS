using UnityEngine;
using System.Collections.Generic;

public class WarningUI : MonoBehaviour
{
    [SerializeField] private WaveManager _waveManager;
    [SerializeField] private Transform _head;
    [SerializeField] private GameObject _leftIcon;
    [SerializeField] private GameObject _rightIcon;
    [SerializeField] private float _enterViewAngle = 45f;
    [SerializeField] private float _exitViewAngle = 50f;
    [SerializeField] private float _blinkInterval = 0.5f;
    
    private readonly List<Drone> _warningDrones = new List<Drone>();
    private readonly List<ChargeDrone> _chargeDrones = new List<ChargeDrone>();
    private readonly List<ChargeDrone> _warningChargeDrones = new List<ChargeDrone>();

    private void OnEnable()
    {
        _waveManager.DroneSpawned += TrackDrone;
        _waveManager.ChargeDroneSpawned += TrackChargeDrone;
    }

    private void Update()
    {
        UpdateDroneWarnings();
        UpdateChargeDroneWarnings();
        UpdateWarningArrow();
    }

    private void OnDisable()
    {
        _waveManager.DroneSpawned -= TrackDrone;
        _waveManager.ChargeDroneSpawned -= TrackChargeDrone;
    }

    private float GetHorizontalAngle(Vector3 targetPosition)
    {
        // 높이를 빼서 카메라 기준 위아래 차이는 무시하고 좌우 방향만 비교한다.
        Vector3 forward = _head.forward;
        forward.y = 0f;
        Vector3 toTarget = targetPosition - _head.position;
        toTarget.y = 0f;
        
        // UP축 기준이므로 오른쪽은 +, 왼쪽은 _
        // 크기는 시야 판정, 부호는 좌우 판정에 쓴다
        return Vector3.SignedAngle(forward, toTarget, Vector3.up);
    }

    private bool IsBlinkOn()
    {
        return Mathf.Repeat(Time.time, _blinkInterval) < _blinkInterval * 0.5f;
    }

    private void UpdateDroneWarnings()
    {
        for (int i = _warningDrones.Count - 1; i >= 0; i--)
        {
            float angle = Mathf.Abs(GetHorizontalAngle(_warningDrones[i].transform.position));

            if (angle <= _enterViewAngle)
            {
                _warningDrones.RemoveAt(i);
            }
        }
    }

    private void UpdateChargeDroneWarnings()
    {
        foreach (ChargeDrone chargeDrone in _chargeDrones)
        {
            float angle = Mathf.Abs(GetHorizontalAngle(chargeDrone.transform.position));
            bool isWarning = _warningChargeDrones.Contains(chargeDrone);
            
            if (isWarning && (!chargeDrone.IsWarning || angle < _enterViewAngle))
            {
                _warningChargeDrones.Remove(chargeDrone);
            }
            else if (!isWarning && chargeDrone.IsWarning && angle > _exitViewAngle)
            {
                _warningChargeDrones.Add(chargeDrone);
            }
        }
    }

    private void UpdateWarningArrow()
    {
        bool hasLeftWarning = false;
        bool hasRightWarning = false;

        foreach (Drone drone in _warningDrones)
        {
            if (GetHorizontalAngle(drone.transform.position) < 0f)
            {
                hasLeftWarning = true;
            }
            else
            {
                hasRightWarning = true;
            }
        }

        foreach (ChargeDrone chargeDrone in _warningChargeDrones)
        {
            if (GetHorizontalAngle(chargeDrone.transform.position) < 0f)
            {
                hasLeftWarning = true;
            }
            else
            {
                hasRightWarning = true;
            }
        }

        bool isBlinkon = IsBlinkOn();
        _leftIcon.SetActive(hasLeftWarning && isBlinkon);
        _rightIcon.SetActive(hasRightWarning && isBlinkon);
    }

    private void RemoveDroneWarning(Drone drone)
    {
        drone.WarningStarted -= AddWDroneWarning;
        drone.Destroyed -= RemoveDroneWarning;
        _warningDrones.Remove(drone);
    }

    private void AddWDroneWarning(Drone drone)
    {
        // 드론의 경고 중복 등록 막기
        if (_warningDrones.Contains(drone)) return;
        
        float angle = Mathf.Abs(GetHorizontalAngle(drone.transform.position));

        if (angle <= _exitViewAngle) return;
        
        _warningDrones.Add(drone);
    }

    private void TrackDrone(Drone drone)
    {
        drone.WarningStarted += AddWDroneWarning;
        drone.Destroyed += RemoveDroneWarning;
    }
    
    private void RemoveChargeDrone(ChargeDrone chargeDrone)
    {
        chargeDrone.Destroyed -= RemoveChargeDrone;
        _chargeDrones.Remove(chargeDrone);
        // 등록한 경고 목록에서 빼줘야 사라졌을때 경고도 더 이상 발생하지 않는다.
        _warningChargeDrones.Remove(chargeDrone);
    }
    
    private void TrackChargeDrone(ChargeDrone chargeDrone)
    {
        _chargeDrones.Add(chargeDrone);
        chargeDrone.Destroyed += RemoveChargeDrone;
    }
}
