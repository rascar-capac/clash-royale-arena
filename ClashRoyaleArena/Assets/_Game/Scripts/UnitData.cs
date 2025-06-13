using Rascar.Toolbox.Collections;
using UnityEngine;

[CreateAssetMenu]
public class UnitData : ScriptableObject
{
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private AnimatorOverrideController _animatorController;
    [SerializeField] private int _summoningCost;
    [SerializeField] private int _unitCount;
    [SerializeField] private float _spawnSpreadRadius;
    [SerializeField] private float _healthAmount;
    [Space]
    [Header("Mobility")]
    [SerializeField] private int _agentTypeIndex;
    [SerializeField] private int _priority;
    [SerializeField] private float _metersPerSecond;
    [SerializeField] private float _movingSpeedToAnimationRatio;
    [Space]
    [Header("Attack")]
    [SerializeField] private float _detectionRadius;
    // TODO: replace with proper strategy enum
    [SerializeField] private bool _rushesTower;
    [SerializeField] private float _attackDistance;
    [SerializeField] private float _attackDamage;
    [SerializeField] private float _attackPeriod;
    [SerializeField] private bool _attackIsAOE;
    [SerializeField] private bool _friendlyAttack;
    [SerializeField] private bool _attackIsAnimationDriven;
    [SerializeField] private SerializableDictionary<EEffectType, float> _effectToDurationMap;
    [SerializeField] private int _maxAttackersPerTarget = 1;
    [Header("Projectiles")]
    [SerializeField] private float _projectilesMetersPerSecond;
    [SerializeField] private float _projectilesDamage;
    [SerializeField] private float _projectilesDamagePeriod;
    [SerializeField] private bool _projectilesAreAOE;
    [SerializeField] private float _projectilesDamageRadius;
    [SerializeField] private float _projectilesLifetime;
    [SerializeField] private float _projectilesCurveMultiplier;

    public Unit UnitPrefab => _unitPrefab;
    public AnimatorOverrideController AnimatorController => _animatorController;
    public int SummoningCost => _summoningCost;
    public int UnitCount => _unitCount;
    public float SpawnSpreadRadius => _spawnSpreadRadius;
    public float HealthAmount => _healthAmount;

    public int AgentTypeIndex => _agentTypeIndex;
    public int Priority => _priority;
    public float MetersPerSecond => _metersPerSecond;
    public float MovingSpeedToAnimationRatio => _movingSpeedToAnimationRatio;

    public float DetectionRadius => _detectionRadius;
    public bool RushesTower => _rushesTower;
    public float AttackDistance => _attackDistance;
    public float AttackDamage => _attackDamage;
    public float AttackPeriod => _attackPeriod;
    public float AttackDamagePerSecond => _attackDamage / _attackPeriod;
    public bool AttackIsAOE => _attackIsAOE;
    public bool FriendlyAttack => _friendlyAttack;
    public bool AttackIsAnimationDriven => _attackIsAnimationDriven;
    public SerializableDictionary<EEffectType, float> EffectToDurationMap => _effectToDurationMap;
    public int MaxAttackersPerTarget => _maxAttackersPerTarget;

    public float ProjectilesMetersPerSecond => _projectilesMetersPerSecond;
    public float ProjectilesDamage => _projectilesDamage;
    public float ProjectilesDamagePerSecond => _projectilesDamage / (_projectilesDamagePeriod != 0f ? _projectilesDamagePeriod : _attackPeriod);
    public float ProjectilesDamagePeriod => _projectilesDamagePeriod;
    public bool ProjectilesAreAOE => _projectilesAreAOE;
    public float ProjectilesDamageRadius => _projectilesDamageRadius;
    public float ProjectilesLifetime => _projectilesLifetime;
    public float ProjectilesCurveMultiplier => _projectilesCurveMultiplier;
}
