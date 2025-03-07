using UnityEngine;
using UnityEngine.AI;

public class Unit : MonoBehaviour
{
    [SerializeField] private TargetSelector _targetSelector;
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private TargetAttacker _targetAttacker;
    [SerializeField] private CapsuleCollider _collider;

    public void Initialize(UnitData data, TeamManager enemyTeam)
    {
        Animator visuals = Instantiate(data.VisualsPrefab, transform);

        _targetSelector.Initialize(data.DetectionRadius, enemyTeam);

        NavMeshBuildSettings navMeshSettings = NavMesh.GetSettingsByIndex(data.AgentTypeIndex);
        _navMeshAgent.agentTypeID = navMeshSettings.agentTypeID;
        _navMeshAgent.speed = data.MetersPerSecond;
        _navMeshAgent.radius = navMeshSettings.agentRadius;
        _navMeshAgent.height = navMeshSettings.agentHeight;

        _targetAttacker.Initialize(data.AttackDistance, enemyTeam, visuals);

        _collider.radius = navMeshSettings.agentRadius;
        _collider.height = navMeshSettings.agentHeight;
        _collider.center = _collider.height * 0.5f * Vector3.up;

        gameObject.name = data.name;
    }
}