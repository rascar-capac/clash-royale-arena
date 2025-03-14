using UnityEngine;

[CreateAssetMenu]
public class UnitData : ScriptableObject
{
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private int _summoningCost;
    [SerializeField] private float _detectionRadius;
    [SerializeField] private int _agentTypeIndex;
    [SerializeField] private float _metersPerSecond;
    [SerializeField] private float _speedToAnimationRatio;
    [SerializeField] private float _healthAmount;
    [SerializeField] private float _attackDistance;
    [SerializeField] private float _attackDamage;
    [SerializeField] private float _attackPeriod;
    // would be nice to fetch this automatically
    [SerializeField] private float _attackAnimationDuration;
    [SerializeField] private bool _friendlyAttack;
    [SerializeField] private int _unitCount;
    [SerializeField] private float _spawnSpreadRadius;

    public Unit UnitPrefab => _unitPrefab;
    public int SummoningCost => _summoningCost;
    public float DetectionRadius => _detectionRadius;
    public int AgentTypeIndex => _agentTypeIndex;
    public float MetersPerSecond => _metersPerSecond;
    public float SpeedToAnimationRatio => _speedToAnimationRatio;
    public float HealthAmount => _healthAmount;
    public float AttackDistance => _attackDistance;
    public float AttackDamage => _attackDamage;
    public float AttackSpeedMultiplier => _attackPeriod / _attackAnimationDuration;
    public bool FriendlyAttack => _friendlyAttack;
    public int UnitCount => _unitCount;
    public float SpawnSpreadRadius => _spawnSpreadRadius;
}
