using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.UI;

public class Unit : MonoBehaviour
{
    [SerializeField] private UnitData _data;
    [SerializeField] private TargetSelector _targetSelector;
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private TargetAttacker _targetAttacker;
    [SerializeField] private CapsuleCollider _collider;
    [SerializeField] private Animator _animator;
    [SerializeField] private Health _health;
    [SerializeField] private Death _death;
    [SerializeField] private Canvas _canvas;
    [SerializeField] private Image _gaugeImage;

    [SerializeField] private UnityEvent _onInitialized = new();

    public UnitData Data => _data;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public TeamManager OwningTeam { get; private set; }

    public UnityEvent OnInitialized => _onInitialized;
    public UnityEvent<Unit> OnDead { get; } = new();

    public void Initialize(UnitData data, TeamManager owningTeam, TeamManager enemyTeam)
    {
        if (_data == null)
        {
            _data = data;
        }

        OwningTeam = owningTeam;

        if (_animator != null)
        {
            _animator.runtimeAnimatorController = _data.AnimatorController;
            _animator.Play(0, -1, Random.value);
            _animator.SetFloat("walkingSpeedMultiplier", _data.MetersPerSecond * _data.MovingSpeedToAnimationRatio);
        }

        _targetSelector.Initialize(_data.DetectionRadius, _data.AttackableLayers, enemyTeam);

        NavMeshBuildSettings navMeshSettings = NavMesh.GetSettingsByIndex(_data.AgentTypeIndex);
        _navMeshAgent.agentTypeID = navMeshSettings.agentTypeID;
        _navMeshAgent.speed = _data.MetersPerSecond;
        _navMeshAgent.radius = navMeshSettings.agentRadius;
        _navMeshAgent.height = navMeshSettings.agentHeight;

        _targetAttacker.Initialize(_data, owningTeam, enemyTeam);

        _collider.radius = navMeshSettings.agentRadius;
        _collider.height = navMeshSettings.agentHeight;
        _collider.center = _collider.height * 0.5f * Vector3.up;

        if (_health != null)
        {
            _health.Initialize(_data.HealthAmount);
        }

        _gaugeImage.color = owningTeam.TeamColor;

        gameObject.name = _data.name;

        _onInitialized.Invoke();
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
        if (_death != null)
        {
            _death.OnDead.AddListener(Death_OnDead);
        }
    }
}