using UnityEngine;
using UnityEngine.AI;

public class Unit : MonoBehaviour
{
    [SerializeField] private TargetSelector _targetSelector;
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private TargetAttacker _targetAttacker;
    [SerializeField] private CapsuleCollider _collider;

    public UnitData Data { get; private set; }
    public NavMeshAgent NavMeshAgent => _navMeshAgent;

    public void Initialize(UnitData data, TeamManager enemyTeam)
    {
        Data = data;

        Animator visuals = Instantiate(Data.VisualsPrefab, transform);
        visuals.SetFloat("walkingSpeed", Data.MetersPerSecond * Data.SpeedToAnimationRatio);

        _targetSelector.Initialize(Data.DetectionRadius, enemyTeam);

        NavMeshBuildSettings navMeshSettings = NavMesh.GetSettingsByIndex(Data.AgentTypeIndex);
        _navMeshAgent.agentTypeID = navMeshSettings.agentTypeID;
        _navMeshAgent.speed = Data.MetersPerSecond;
        _navMeshAgent.radius = navMeshSettings.agentRadius;
        _navMeshAgent.height = navMeshSettings.agentHeight;

        _targetAttacker.Initialize(Data.AttackDistance, enemyTeam, visuals);

        _collider.radius = navMeshSettings.agentRadius;
        _collider.height = navMeshSettings.agentHeight;
        _collider.center = _collider.height * 0.5f * Vector3.up;

        gameObject.name = Data.name;
    }

    // maybe only instantiating the visuals would be better
    public void SetAsDummy(bool isDummy)
    {
        _targetSelector.enabled = !isDummy;
        _navMeshAgent.enabled = !isDummy;
        _targetAttacker.enabled = !isDummy;
        _collider.enabled = !isDummy;
    }
}