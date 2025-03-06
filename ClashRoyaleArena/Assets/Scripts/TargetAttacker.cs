using UnityEngine;
using UnityEngine.AI;

public class TargetAttacker : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private TargetSelector _targetSelector;
    [SerializeField] private float _destinationUpdatePeriod = 0.1f;
    [SerializeField] private float _attackDistance = 0.5f;

    private float _updateTimer;
    private Collider _target;

    private void CheckUpdateTime()
    {
        _updateTimer -= Time.deltaTime;

        while (_updateTimer < 0f)
        {
            _target = _targetSelector.FindTarget();
            Vector3 destination = FindNearestAttackSpot();
            _navMeshAgent.SetDestination(destination);
            _updateTimer += _destinationUpdatePeriod;
        }
    }

    private Vector3 FindNearestAttackSpot()
    {
        Vector3 direction = (transform.position - _target.transform.position).normalized;
        direction.y = 0;

        Vector3 targetClosestPoint = _target.ClosestPoint(transform.position);
        Vector3 targetPivotToClosestPoint = targetClosestPoint - _target.transform.position;
        targetPivotToClosestPoint.y = 0;

        return _target.transform.position + direction * (_navMeshAgent.radius + targetPivotToClosestPoint.magnitude + _attackDistance);
    }

    private void AttackIfDestinationReached()
    {
        bool destination_is_reached = !_navMeshAgent.pathPending && _navMeshAgent.remainingDistance <= _navMeshAgent.stoppingDistance;

        if (destination_is_reached)
        {
            Attack();
        }
    }

    private void Attack()
    {
        GetComponentInChildren<MeshRenderer>().material.color = Color.red;
        //lerp
        Vector3 direction = (_target.transform.position - transform.position).normalized;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);
        //animation
    }

    private void Update()
    {
        CheckUpdateTime();
        AttackIfDestinationReached();
    }
}
