using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private WaveDataSO _waveData;
    [SerializeField] private Drone _dronePrefab;
    [SerializeField] private ChargeDrone _chargeDronePrefab;
    [SerializeField] private Transform _waypointRoot;
    [SerializeField] private Collider _playerBody;

    private int _remainEnemyCount;
    public event Action AllWavesCleared;
    public event Action<int> BreakTimeStart;
    public event Action<Drone> DroneSpawned;
    public event Action<ChargeDrone> ChargeDroneSpawned;

    public void StartWaves()
    {
        StartCoroutine(RunWaveFlow());
    }

    public void StopWaves()
    {
        StopAllCoroutines();
    }

    private IEnumerator RunWaveFlow()
    {
        for (int i = 0; i < _waveData.WaveCount; i++)
        {
            BreakTimeStart?.Invoke(i + 1);
            yield return new WaitForSeconds(_waveData.BreakTime);
            yield return RunWave(_waveData.GetWave(i));
        }
        AllWavesCleared?.Invoke();
    }

    private IEnumerator RunWave(WaveInfo wave)
    {
        _remainEnemyCount = wave.DroneCount + wave.ChargeDroneCount;
        int remainChargeDroneCount = wave.ChargeDroneCount;

        // 초기 스폰 물량이 해당 웨이브 총 드론수보다 많게 생성하는 경우 방지
        int firstSpawnCount = Mathf.Min(wave.FirstSpawnCount, wave.DroneCount);
        for (int i = 0; i < firstSpawnCount; i++)
        {
            SpawnDrone(wave.DroneFireInterval);
        }

        if (remainChargeDroneCount > 0)
        {
            SpawnChargeDrone();
            remainChargeDroneCount--;
        }
        
        // 초기 스폰 완료후 생성 간격에 따라 1기씩 적 생성
        WaitForSeconds spawnWait = new WaitForSeconds(wave.SpawnInterval);
        for (int i = 0; i < remainChargeDroneCount; i++)
        {
            yield return spawnWait;
            SpawnChargeDrone();
        }
        for (int i = firstSpawnCount; i < wave.DroneCount; i++)
        {
            yield return spawnWait;
            SpawnDrone(wave.DroneFireInterval);
        }
        
        // 남은 적이 0이 될때까지 대기 = 웨이브 진행 = 게임 진행
        yield return new WaitUntil(() => _remainEnemyCount == 0);
    }
    

    private void SpawnDrone(float fireInterval)
    {
        Transform spawnPoint = _waypointRoot.GetChild(Random.Range(0, _waypointRoot.childCount));
        Drone drone = Instantiate(_dronePrefab, spawnPoint.position, Quaternion.identity);
        // drone의 start보다 먼저 초기화 되어야 한다
        drone.Initialize(_waypointRoot, _playerBody, fireInterval);
        drone.Destroyed += DroneDestroyed;
        DroneSpawned?.Invoke(drone);
    }

    private void SpawnChargeDrone()
    {
        Transform spawnPoint = _waypointRoot.GetChild(Random.Range(0, _waypointRoot.childCount));
        ChargeDrone chargeDrone = Instantiate(_chargeDronePrefab, spawnPoint.position, Quaternion.identity);
        chargeDrone.Initialize(_waypointRoot, _playerBody);
        chargeDrone.Destroyed += ChargeDroneDestroyed;
        ChargeDroneSpawned?.Invoke(chargeDrone);
    }

    private void DroneDestroyed(Drone drone)
    {
        _remainEnemyCount--;
    }

    private void ChargeDroneDestroyed(ChargeDrone chargeDrone)
    {
        _remainEnemyCount--;
    }
}
