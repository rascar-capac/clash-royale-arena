using UnityEngine;

[CreateAssetMenu]
public class UnitData : ScriptableObject
{
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private float _detectionRadius;
    [SerializeField] private int _agentTypeIndex;
    [SerializeField] private float _metersPerSecond;
    [SerializeField] private float _speedToAnimationRatio;
    [SerializeField] private float _attackDistance;

    public Unit UnitPrefab => _unitPrefab;
    public float DetectionRadius => _detectionRadius;
    public int AgentTypeIndex => _agentTypeIndex;
    public float MetersPerSecond => _metersPerSecond;
    public float SpeedToAnimationRatio => _speedToAnimationRatio;
    public float AttackDistance => _attackDistance;
}
