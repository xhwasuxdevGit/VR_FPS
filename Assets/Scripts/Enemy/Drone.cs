using System;
using Random = UnityEngine.Random;
using UnityEngine;

public class Drone : MonoBehaviour
{
    private enum DroneState
    {
        Move,
        Warning,
        Fire
    }
    
    [SerializeField] private DroneDataSO _droneData;
    [SerializeField] private EnemyProjectile _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _fireWarning;

    public event Action<Drone> WarningStarted;
    public event Action<Drone> Destroyed;
    
    private const int StartWaypointIndex = -1;
    
    private Rigidbody _rigidbody;
    private Transform _waypointRoot;
    private Collider _playerBody;
    private float _fireInterval;
    private bool _isDestroyed;
    private int _targetIndex = StartWaypointIndex;
    private DroneState _state;
    private float _stateEndTime;

    private void Awake()
    {
        CacheComponents();
    }

    private void Start()
    {
        ChooseNextWaypoint();
        ChangeState(DroneState.Move);
    }

    private void FixedUpdate()
    {
        UpdateState();
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    
    private void ChooseNextWaypoint()
    {
        int previousIndex = _targetIndex;

        do
        {
            _targetIndex = Random.Range(0, _waypointRoot.childCount);
        }
        while (previousIndex == _targetIndex);
    }

    private void ChangeState(DroneState nextState)
    {
        _state = nextState;
        _fireWarning.SetActive(nextState == DroneState.Warning);

        switch (nextState)
        {
            case DroneState.Move:
                _stateEndTime = Time.time + _fireInterval;
                break;
            case DroneState.Warning:
                _stateEndTime = Time.time + _droneData.WarningDuration;
                WarningStarted?.Invoke(this);
                break;
        }
    }

    private void UpdateState()
    {
        switch (_state)
        {
            case DroneState.Move:
                Move();
                
                if (Time.time >= _stateEndTime)
                {
                    ChangeState(DroneState.Warning);
                }
                break;
            
            case DroneState.Warning:
                if (Time.time >= _stateEndTime)
                {
                    ChangeState(DroneState.Fire);
                }
                break;
            
            case DroneState.Fire:
                Fire();
                ChangeState(DroneState.Move);
                break;
        }
    }
    
    private void Move()
    {
        Vector3 targetPosition = _waypointRoot.GetChild(_targetIndex).position;
        float moveDelta = _droneData.MoveSpeed * Time.deltaTime;
        Vector3 nextPosition = Vector3.MoveTowards(_rigidbody.position, targetPosition, moveDelta);
        
        _rigidbody.MovePosition(nextPosition);
        
        if(nextPosition == targetPosition)
        {
            ChooseNextWaypoint();
        }
    }

    private void Fire()
    {
        _firePoint.LookAt(_playerBody.bounds.center);
        EnemyProjectile projectile = Instantiate(_projectilePrefab, _firePoint.position, _firePoint.rotation);
        projectile.Launch(_droneData.ProjectileSpeed, _droneData.ProjectileLifeTime, _droneData.ProjectileDamage);
    }

    // Instantiate 직후 초기화 필요(start보다 먼저 호출)
    public void Initialize(Transform waypointRoot, Collider playerBody, float fireInterval)
    {
        _waypointRoot = waypointRoot;
        _playerBody = playerBody;
        _fireInterval = fireInterval;
    }
    
    public void TakeDamage()
    {
        if (_isDestroyed) return;
        
        _isDestroyed = true;
        Destroyed?.Invoke(this);
        Destroy(gameObject);
    }
    
}
