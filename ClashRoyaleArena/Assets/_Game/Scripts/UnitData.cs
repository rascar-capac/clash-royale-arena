using Rascar.Toolbox.Collections;
using UnityEngine;

[CreateAssetMenu]
public class UnitData : ScriptableObject
{
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private int _summoningCost;
    [SerializeField] private float _detectionRadius;
    [SerializeField] private int _agentTypeIndex;
    [SerializeField] private float _metersPerSecond;
    [SerializeField] private float _movingSpeedToAnimationRatio;
    [SerializeField] private float _healthAmount;
    [SerializeField] private float _attackDistance;
    [SerializeField] private float _attackDamage;
    [SerializeField] private bool _attackIsAOE;
    [SerializeField] private bool _friendlyAttack;
    [SerializeField] private float _attackPeriod;
    // would be nice to fetch this automatically
    [Tooltip("Put 0 here if the attack period shouldn't be driven by the animation.")]
    [SerializeField] private float _attackAnimationDuration;
    [SerializeField] private SerializableDictionary<EEffectType, float> _effectToDurationMap;
    [SerializeField] private int _unitCount;
    [SerializeField] private float _spawnSpreadRadius;

    public Unit UnitPrefab => _unitPrefab;
    public int SummoningCost => _summoningCost;
    public float DetectionRadius => _detectionRadius;
    public int AgentTypeIndex => _agentTypeIndex;
    public float MetersPerSecond => _metersPerSecond;
    public float MovingSpeedToAnimationRatio => _movingSpeedToAnimationRatio;
    public float HealthAmount => _healthAmount;
    public float AttackDistance => _attackDistance;
    public float AttackDamage => _attackDamage;
    public bool AttackIsAOE => _attackIsAOE;
    public bool FriendlyAttack => _friendlyAttack;
    public float AttackEffectPeriod => _attackAnimationDuration == 0f ? _attackPeriod : 0f;
    public float AttackAnimationSpeedMultiplier => _attackAnimationDuration == 0f ? 1f : _attackPeriod / _attackAnimationDuration;
    public SerializableDictionary<EEffectType, float> EffectToDurationMap => _effectToDurationMap;
    public int UnitCount => _unitCount;
    public float SpawnSpreadRadius => _spawnSpreadRadius;
}