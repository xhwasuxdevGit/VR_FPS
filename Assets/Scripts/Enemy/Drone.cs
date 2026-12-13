using UnityEngine;

public class Drone : MonoBehaviour
{
    private enum DroneState
    {
        Move,
        Warning,
        Fire
    }
    
    [SerializeField] private Transform _waypointRoot;
    [SerializeField] private DroneDataSO _droneData;
    [SerializeField] private EnemyProjectile _projectilePrefab;
    [SerializeField] private Collider _playerBody;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _fireWarning;

    private const int StartWaypointIndex = -1;
    
    private Rigidbody _rigidbody;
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
                _stateEndTime = Time.time + _droneData.FireInterval;
                break;
            case DroneState.Warning:
                _stateEndTime = Time.time + _droneData.WarningDuration;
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
        projectile.Launch(_droneData.ProjectileSpeed, _droneData.ProjectileLifeTime);
    }
    
    public void TakeDamage()
    {
        Destroy(gameObject);
    }
    
}
