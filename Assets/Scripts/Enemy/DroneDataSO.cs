using UnityEngine;

[CreateAssetMenu(fileName = "DroneDataSO", menuName = "Scriptable Objects/DroneDataSO")]
public class DroneDataSO : ScriptableObject
{
    [SerializeField] private float _moveSpeed;
    
    public float MoveSpeed => _moveSpeed;
}
