using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class TargetAttacker : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private TargetSelector _targetSelector;
    [SerializeField] private AWeapon _weapon;
    [SerializeField] private float _destinationUpdatePeriod = 0.1f;
    [SerializeField] private float _attackDistance = 0.5f;
    [SerializeField] private float _tolerance = 0.1f;
    [SerializeField] private float _rotationCorrectionDuration = 0.5f;

    private TeamManager _enemyTeam;
    private float _updateTimer;
    private Collider _target;
    private bool _targetIsUnit;
    private Quaternion _deriv = default;

    public void Initialize(float attackDistance, TeamManager ownerTeam, TeamManager enemyTeam, float attackDamage, bool attackIsAOE, float attackEffectPeriod, bool friendlyAttack, Dictionary<EEffectType, float> effectToDurationMap)
    {
        _attackDistance = attackDistance;
        _enemyTeam = enemyTeam;
        _weapon.Initialize(attackDistance, attackDamage, attackIsAOE, attackEffectPeriod, friendlyAttack, ownerTeam, effectToDurationMap);
    }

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

        if (_weapon.IsAttacking)
        {
            return;
        }

        _target = _targetSelector.FindTarget();
        _targetIsUnit = _target != null;

        if (!_targetIsUnit)
        {
            _target = TargetSelector.GetClosest(_enemyTeam.TowerList, transform.position);
        }

        if (_target != null)
        {
            Vector3 destination = FindNearestAttackSpot();
            _navMeshAgent.SetDestination(destination);
        }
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

    private void AttackTargetIfCloseEnough()
    {
        bool target_is_close_enough = _target != null && (_target.transform.position - transform.position).magnitude - _navMeshAgent.radius - GetTargetPivotToClosestPoint().magnitude < _attackDistance + _tolerance;

        if (target_is_close_enough)
        {
            Attack();
            _navMeshAgent.ResetPath();
        }
        else
        {
            _weapon.StopAttack();
        }
    }

    private void Attack()
    {
        Vector3 direction = (_target.transform.position - transform.position).normalized;
        direction.y = 0;
        transform.rotation = SmoothDamp(transform.rotation, Quaternion.LookRotation(direction), ref _deriv, _rotationCorrectionDuration);

        _weapon.StartAttack(_target.gameObject);
    }

    private void Update()
    {
        AttackTargetIfCloseEnough();
        CheckDestinationUpdateTime();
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

    public static Quaternion SmoothDamp(Quaternion rot, Quaternion target, ref Quaternion deriv, float time)
    {
        if (Time.deltaTime < Mathf.Epsilon) return rot;
        // account for double-cover
        var Dot = Quaternion.Dot(rot, target);
        var Multi = Dot > 0f ? 1f : -1f;
        target.x *= Multi;
        target.y *= Multi;
        target.z *= Multi;
        target.w *= Multi;
        // smooth damp (nlerp approx)
        var Result = new Vector4(
            Mathf.SmoothDamp(rot.x, target.x, ref deriv.x, time),
            Mathf.SmoothDamp(rot.y, target.y, ref deriv.y, time),
            Mathf.SmoothDamp(rot.z, target.z, ref deriv.z, time),
            Mathf.SmoothDamp(rot.w, target.w, ref deriv.w, time)
        ).normalized;

        // ensure deriv is tangent
        var derivError = Vector4.Project(new Vector4(deriv.x, deriv.y, deriv.z, deriv.w), Result);
        deriv.x -= derivError.x;
        deriv.y -= derivError.y;
        deriv.z -= derivError.z;
        deriv.w -= derivError.w;

        return new Quaternion(Result.x, Result.y, Result.z, Result.w);
    }
}
