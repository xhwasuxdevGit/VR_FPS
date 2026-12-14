using System;
using UnityEngine;

[Serializable] // WaveDataSO에서 배열원소로 인스펙터에서 연결하기 위해
public class WaveInfo
{
    [SerializeField] private int _droneCount;
    [SerializeField] private int _chargeDroneCount;
    [SerializeField] private int _firstSpawnCount;
    [SerializeField] private float _spawnInterval;
    [SerializeField] private float _droneFireInterval;
    
    public int DroneCount => _droneCount;
    public int ChargeDroneCount => _chargeDroneCount;
    public int FirstSpawnCount => _firstSpawnCount;
    public float SpawnInterval => _spawnInterval;
    public float DroneFireInterval => _droneFireInterval;
}
