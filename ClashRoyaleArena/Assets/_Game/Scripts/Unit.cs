using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class Unit : MonoBehaviour
{
    [SerializeField] private TargetSelector _targetSelector;
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private TargetAttacker _targetAttacker;
    [SerializeField] private CapsuleCollider _collider;
    [SerializeField] private Animator _animator;
    [SerializeField] private Health _health;
    [SerializeField] private Death _death;
    [SerializeField] private AWeapon _weapon;
    [SerializeField] private Canvas _canvas;

    public UnitData Data { get; private set; }
    public NavMeshAgent NavMeshAgent => _navMeshAgent;

    public UnityEvent<Unit> OnDead { get; } = new();

    public void Initialize(UnitData data, TeamManager enemyTeam)
    {
        Data = data;

        _animator.SetFloat("walkingSpeedMultiplier", Data.MetersPerSecond * Data.SpeedToAnimationRatio);
        _animator.Play(0, -1, Random.value);
        _animator.SetFloat("attackingSpeedMultiplier", Data.AttackSpeedMultiplier);

        _targetSelector.Initialize(Data.DetectionRadius, enemyTeam);

        NavMeshBuildSettings navMeshSettings = NavMesh.GetSettingsByIndex(Data.AgentTypeIndex);
        _navMeshAgent.agentTypeID = navMeshSettings.agentTypeID;
        _navMeshAgent.speed = Data.MetersPerSecond;
        _navMeshAgent.radius = navMeshSettings.agentRadius;
        _navMeshAgent.height = navMeshSettings.agentHeight;

        _targetAttacker.Initialize(Data.AttackDistance, enemyTeam);

        _collider.radius = navMeshSettings.agentRadius;
        _collider.height = navMeshSettings.agentHeight;
        _collider.center = _collider.height * 0.5f * Vector3.up;

        _health.Initialize(Data.HealthAmount);

        _weapon.Initialize(Data.AttackDamage, Data.FriendlyAttack);

        gameObject.name = Data.name;
    }

    public void SetAsDummy(bool isDummy)
    {
        _targetSelector.enabled = !isDummy;
        _navMeshAgent.enabled = !isDummy;
        _targetAttacker.enabled = !isDummy;
        _collider.enabled = !isDummy;
        _canvas.gameObject.SetActive(!isDummy);
    }

    private void Death_OnDead()
    {
        OnDead.Invoke(this);
    }

    private void Awake()
    {
        _death.OnDead.AddListener(Death_OnDead);
    }
}