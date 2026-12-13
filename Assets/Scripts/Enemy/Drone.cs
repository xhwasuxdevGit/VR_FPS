using UnityEngine;

public class Drone : MonoBehaviour
{
    [SerializeField] private Transform _waypointRoot;
    [SerializeField] private DroneDataSO _droneData;

    private const int StartWaypointIndex = -1;
    
    private Rigidbody _rigidbody;
    private int _targetIndex = StartWaypointIndex;

    private void Awake()
    {
        CacheComponents();
    }

    private void Start()
    {
        ChooseNextWaypoint();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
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

    private void ChooseNextWaypoint()
    {
        int previousIndex = _targetIndex;

        do
        {
            _targetIndex = Random.Range(0, _waypointRoot.childCount);
        }
        while (previousIndex == _targetIndex);
    }

    public void TakeDamage()
    {
        Destroy(gameObject);
    }

}
