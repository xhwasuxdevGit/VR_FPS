using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Random = UnityEngine.Random;

public class ChargeDrone : MonoBehaviour
{
    private enum ChargeDroneState
    {
        Move,
        Fire,
        Grabbed,
        disappear,
        Released,
        Thrown,
    }
    
    [SerializeField] private DroneDataSO _droneData;
    [SerializeField] private Transform _chargeEffect;
    [SerializeField] private EnemyProjectile _chargeEffectPrefab;

    public event Action<ChargeDrone> Destroyed;
    public bool IsWarning => _state == ChargeDroneState.Move || _state == ChargeDroneState.Fire;
    public Vector3 Center => _collider.bounds.center;
    
    // 첫 웨이포인트 선정도 랜덤으로 이루어지게 하기 위해
    private const int StartWaypointIndex = -1;

    private Rigidbody _rigidbody;
    private Transform _waypointRoot;
    private Collider _playerBody;
    private int _targetIndex = StartWaypointIndex;
    private Vector3 _chargeEffectMaxScale;
    private ChargeDroneState _state;
    private float _chargeTimer;
    private XRGrabInteractable _grabInteractable;
    private Collider _collider;
    private bool _isDestroyed;
    private float _thrownEndTime;

    private void Awake()
    {
        CacheComponents();
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _grabInteractable = GetComponent<XRGrabInteractable>();
        _collider = GetComponent<Collider>();
        // 프리팹에서 맞춘 크기를 기억하여 충전 완료시 크기로 사용
        _chargeEffectMaxScale = _chargeEffect.localScale;
    }

    private void Start()
    {
        ChooseNextWaypoint();
        ResetCharge();
    }

    private void FixedUpdate()
    {
        UpdateState();
    }

    private void OnCollisionEnter(Collision collision)
    {
        HitEnemy(collision);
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
    
    private void ResetCharge()
    {
        _chargeTimer = 0f;
        UpdateChargeEffect();
    }
    
    private void UpdateChargeEffect()
    {
        float chargeRatio = _chargeTimer / _droneData.ChargeTime;
        _chargeEffect.localScale = _chargeEffectMaxScale * chargeRatio;
    }
    
    private void UpdateState()
    {
        switch (_state)
        {
            case ChargeDroneState.Move:
                Move();
                Charge();

                if (_chargeTimer >= _droneData.ChargeTime)
                {
                    _state = ChargeDroneState.Fire;
                }
                break;
            
            case ChargeDroneState.Fire:
                Fire();
                ResetCharge();
                _state = ChargeDroneState.Move;
                break;
            
            case ChargeDroneState.Grabbed:
                break;
            
            case ChargeDroneState.disappear:
                Sink();
                break;
            
            case ChargeDroneState.Released:
                JudgeRelease();
                break;
            
            case ChargeDroneState.Thrown:
                if (Time.time >= _thrownEndTime)
                {
                    Die();
                }
                break;
        }
    }
    
    private void Move()
    {
        Vector3 targetPosition = _waypointRoot.GetChild(_targetIndex).position;
        float moveDelta = _droneData.MoveSpeed * Time.deltaTime;
        Vector3 nextPosition = Vector3.MoveTowards(_rigidbody.position, targetPosition, moveDelta);
        
        _rigidbody.MovePosition(nextPosition);

        if (nextPosition == targetPosition)
        {
            ChooseNextWaypoint();
        }
    }
    
    private void Charge()
    {
        _chargeTimer += Time.deltaTime;
        UpdateChargeEffect();
    }

    private void Sink()
    {
        Vector3 nextPosition = _rigidbody.position + Vector3.down * (_droneData.SinkSpeed * Time.deltaTime);
        _rigidbody.MovePosition(nextPosition);
    }

    private void Fire()
    {
        EnemyProjectile chargeProjectile = Instantiate(_chargeEffectPrefab, _chargeEffect.position, Quaternion.identity);
        chargeProjectile.transform.LookAt(_playerBody.bounds.center);
        chargeProjectile.Launch(_droneData.ProjectileSpeed, _droneData.ProjectileLifeTime, _droneData.ProjectileDamage);
    }
    
    private void HitEnemy(Collision collision)
    {
        
        if (_state != ChargeDroneState.Thrown) return;

        GameObject other = collision.gameObject;

        if (other.TryGetComponent(out Drone drone))
        {
            drone.TakeDamage();
            Die();
            return;
        }

        if (other.TryGetComponent(out ChargeDrone chargeDrone))
        {
            chargeDrone.TakeDamage();
            Die();
        }
        
    }
    
    private void Die()
    {
        if (_isDestroyed) return;
        _isDestroyed = true;
        Destroyed?.Invoke(this);
        Destroy(gameObject);
    }

    private void StartThrow()
    {
        _state = ChargeDroneState.Thrown;
        _grabInteractable.enabled = false;
        _thrownEndTime = Time.time + _droneData.ThrowFlyingTime;
    }

    private void ResumeMove()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.isKinematic = true;
        _state = ChargeDroneState.Move;
    }
    
    private void JudgeRelease()
    {
        float releaseSpeed = _rigidbody.linearVelocity.magnitude;

        if (releaseSpeed >= _droneData.ThrowSpeedStandard)
        {
            StartThrow();
            return;
        }

        ResumeMove();
    }

    public void Initialize(Transform waypointRoot, Collider playerBody)
    {
        _waypointRoot = waypointRoot;
        _playerBody = playerBody;
    }

    public void Grab()
    {
        _state = ChargeDroneState.Grabbed;
    }

    public void Release(bool canThrow)
    {
        if (!canThrow)
        {
            _state = ChargeDroneState.Move;
            return;
        }
        
        _rigidbody.isKinematic = false;
        _state = ChargeDroneState.Released;
        
    }
    
    public void ChargeEnergy()
    {
        _state = ChargeDroneState.disappear;
        _grabInteractable.enabled = false;
        Destroyed?.Invoke(this);
        Destroy(gameObject, _droneData.DisappearTime);
    }

    public void TakeDamage()
    {
        if (_state == ChargeDroneState.disappear) return;

        Die();
    }
}
