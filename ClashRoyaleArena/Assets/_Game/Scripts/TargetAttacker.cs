using Rascar.Toolbox.Utilities;
using UnityEngine;
using UnityEngine.AI;

public class TargetAttacker : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private TargetSelector _targetSelector;
    [SerializeField] private AWeapon _weapon;
    [SerializeField] private float _updatePeriod = 0.1f;
    [SerializeField] private float _attackDistance = 0.5f;
    [SerializeField] private float _tolerance = 0.1f;
    [SerializeField] private float _rotationCorrectionDuration = 0.5f;

    private Unit _unit;
    private float _updateTimer;
    private Health _target;
    private bool _targetIsUnit;
    private Quaternion _deriv = default;

    public void Initialize(UnitData data, TeamManager ownerTeam, Unit unit)
    {
        _attackDistance = data.AttackDistance;
        _unit = unit;
        _unit.OnDead.AddListener(Unit_OnDead);

        if (_weapon != null)
        {
            _weapon.Initialize(data, ownerTeam);
        }
    }

    private void CheckUpdateTime()
    {
        _updateTimer -= Time.deltaTime;

        while (_updateTimer < 0f)
        {
            UpdateGridCell();
            UpdateTarget();
            AttackTargetIfCloseEnough();
            UpdateDestination();

            _updateTimer += _updatePeriod;
        }
    }

    private void UpdateGridCell()
    {
        Game.Instance.Grid.Move(_unit);
    }

    private void UpdateTarget()
    {
        //targetIsUnit not assigned anymore

        if (_target != null)
        {
            _target.AttackersCount--;
        }

        _target = _targetSelector.FindTarget();

        if (_target != null)
        {
            _target.AttackersCount++;
        }
    }

    private void AttackTargetIfCloseEnough()
    {
        if (_weapon == null)
        {
            return;
        }

        bool targetIsCloseEnough = _target != null && (_target.transform.position - transform.position).magnitude - _navMeshAgent.radius - GetTargetPivotToClosestPoint().magnitude < _attackDistance + _tolerance;

        if (targetIsCloseEnough)
        {
            if (!_weapon.IsAttacking || _weapon.Target != _target)
            {
                _weapon.StartAttack(_target);
                _navMeshAgent.ResetPath();
            }
        }
        else
        {
            _weapon.StopAttack();
        }
    }

    private void UpdateDestination()
    {
        if (_weapon != null && _weapon.IsAttacking)
        {
            return;
        }

        if (_target == null)
        {
            return;
        }

        Vector3 destination = FindNearestAttackSpot();
        _navMeshAgent.SetDestination(destination);
    }

    private Vector3 FindNearestAttackSpot()
    {
        Vector3 targetPivotToClosestPoint = GetTargetPivotToClosestPoint();

        if ((transform.position - _target.transform.position).sqrMagnitude < Mathf.Pow(_navMeshAgent.radius + _attackDistance, 2) + targetPivotToClosestPoint.sqrMagnitude)
        {
            return transform.position;
        }

        Vector3 direction = (transform.position - _target.transform.position).normalized;
        direction.y = 0;

        return _target.transform.position + direction * (_navMeshAgent.radius + GetTargetPivotToClosestPoint().magnitude + _attackDistance);
    }

    private Vector3 GetTargetPivotToClosestPoint()
    {
        Vector3 targetClosestPoint = _target.Collider.ClosestPoint(transform.position);
        Vector3 targetPivotToClosestPoint = targetClosestPoint - _target.transform.position;
        targetPivotToClosestPoint.y = 0;

        return targetPivotToClosestPoint;
    }

    private void UpdateAttackDirection()
    {
        if (_weapon != null && !_weapon.IsAttacking)
        {
            return;
        }

        if (_target == null)
        {
            return;
        }

        Vector3 direction = (_target.transform.position - transform.position).normalized;
        direction.y = 0;
        transform.rotation = MathUtils.SmoothDamp(transform.rotation, Quaternion.LookRotation(direction), ref _deriv, _rotationCorrectionDuration);
    }

    private void Unit_OnDead(Unit unit)
    {
        if (_target != null)
        {
            _target.AttackersCount--;
        }
    }

    private void Update()
    {
        CheckUpdateTime();
        UpdateAttackDirection();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = _targetIsUnit ? Color.red : Color.blue;
        Gizmos.DrawWireSphere(transform.position, _targetSelector.DetectionRadius);

        if (_weapon != null && _weapon.IsAttacking)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawCube(transform.position + Vector3.up * (_navMeshAgent.height + 1f), Vector3.one * 0.2f);
        }
    }
}
