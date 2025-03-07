using UnityEngine;
using UnityEngine.AI;

public class TargetAttacker : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private TargetSelector _targetSelector;
    [SerializeField] private Animator _animator;
    [SerializeField] private float _destinationUpdatePeriod = 0.1f;
    [SerializeField] private float _attackDistance = 0.5f;
    [SerializeField] private float _tolerance = 0.1f;

    private float _updateTimer;
    private Collider _target;
    private bool _isAttacking;

    private void CheckDestinationUpdateTime()
    {
        _updateTimer -= Time.deltaTime;

        while (_updateTimer < 0f)
        {
            UpdateDestination();
        }
    }

    private void UpdateDestination()
    {
        _updateTimer += _destinationUpdatePeriod;

        if (_isAttacking)
        {
            return;
        }

        _target = _targetSelector.FindTarget();
        Vector3 destination = FindNearestAttackSpot();
        _navMeshAgent.SetDestination(destination);
    }

    private Vector3 FindNearestAttackSpot()
    {
        Vector3 direction = (transform.position - _target.transform.position).normalized;
        direction.y = 0;

        return _target.transform.position + direction * (_navMeshAgent.radius + GetTargetPivotToClosestPoint().magnitude + _attackDistance);
    }

    private Vector3 GetTargetPivotToClosestPoint()
    {
        Vector3 targetClosestPoint = _target.ClosestPoint(transform.position);
        Vector3 targetPivotToClosestPoint = targetClosestPoint - _target.transform.position;
        targetPivotToClosestPoint.y = 0;

        return targetPivotToClosestPoint;
    }

    private void AttackIfCloseEnough()
    {
        if (_target == null)
        {
            return;
        }

        bool target_is_close_enough = (_target.transform.position - transform.position).magnitude - _navMeshAgent.radius - GetTargetPivotToClosestPoint().magnitude < _attackDistance + _tolerance;

        if (target_is_close_enough)
        {
            Attack();
        }
        else
        {
            _isAttacking = false;
            _animator.SetBool("attacking", false);
        }
    }

    private void Attack()
    {
        //lerp
        Vector3 direction = (_target.transform.position - transform.position).normalized;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);

        _isAttacking = true;
        _animator.SetBool("attacking", true);
    }

    private void Awake()
    {
        _animator.Play(0, -1, Random.value);
    }

    private void Update()
    {
        AttackIfCloseEnough();
        CheckDestinationUpdateTime();
    }
}
