using UnityEngine;

[CreateAssetMenu(fileName = "WaveDataSO", menuName = "Scriptable Objects/WaveDataSO")]
public class WaveDataSO : ScriptableObject
{
    [SerializeField] private float _breakTime;
    [SerializeField] private float _textMarkTime;
    [SerializeField] private WaveInfo[] _waves;
    
    public float BreakTime => _breakTime;
    public float TextMarkTime => _textMarkTime;
    public int WaveCount => _waves.Length;
    
    public WaveInfo GetWave(int index) => _waves[index];

}
