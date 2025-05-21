using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.UI;

public class Unit : MonoBehaviour
{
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

    public UnitData Data { get; private set; }
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public TeamManager OwningTeam { get; private set; }

    public UnityEvent OnInitialized => _onInitialized;
    public UnityEvent<Unit> OnDead { get; } = new();

    public void Initialize(UnitData data, TeamManager owningTeam, TeamManager enemyTeam)
    {
        Data = data;
        OwningTeam = owningTeam;

        _animator.runtimeAnimatorController = Data.AnimatorController;
        _animator.Play(0, -1, Random.value);
        _animator.SetFloat("attackingSpeedMultiplier", GetAttackingSpeedMultiplier(Data.AttackIsAnimationDriven, Data.AnimatorController, Data.AttackPeriod));
        _animator.SetFloat("walkingSpeedMultiplier", Data.MetersPerSecond * Data.MovingSpeedToAnimationRatio);

        _targetSelector.Initialize(Data.DetectionRadius, Data.AttackableLayers, enemyTeam);

        NavMeshBuildSettings navMeshSettings = NavMesh.GetSettingsByIndex(Data.AgentTypeIndex);
        _navMeshAgent.agentTypeID = navMeshSettings.agentTypeID;
        _navMeshAgent.speed = Data.MetersPerSecond;
        _navMeshAgent.radius = navMeshSettings.agentRadius;
        _navMeshAgent.height = navMeshSettings.agentHeight;

        _targetAttacker.Initialize(Data, owningTeam, enemyTeam);

        _collider.radius = navMeshSettings.agentRadius;
        _collider.height = navMeshSettings.agentHeight;
        _collider.center = _collider.height * 0.5f * Vector3.up;

        _health.Initialize(Data.HealthAmount);

        _gaugeImage.color = owningTeam.TeamColor;

        gameObject.name = Data.name;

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

    private float GetAttackingSpeedMultiplier(bool attackIsAnimationDriven, AnimatorOverrideController animatorController, float attackPeriod)
    {
        if (attackIsAnimationDriven)
        {
            List<KeyValuePair<AnimationClip, AnimationClip>> overrides = new();
            animatorController.GetOverrides(overrides);

            foreach ((AnimationClip original, AnimationClip @override) in overrides)
            {
                if (original.name == "sword_slash")
                {
                    return @override.length / attackPeriod;
                }
            }
        }

        return 1f;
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