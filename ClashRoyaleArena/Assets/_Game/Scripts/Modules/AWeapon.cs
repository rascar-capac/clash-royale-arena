using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class AWeapon : MonoBehaviour
{
    [SerializeField] private bool _autoAttacks;
    [SerializeField] protected bool _attackIsAOE;

    [SerializeField] private UnityEvent<GameObject> _onAttackOnce = new();
    [SerializeField] private UnityEvent<GameObject> _onAttackStarted = new();
    [SerializeField] private UnityEvent<GameObject> _onAttackStopped = new();
    [SerializeField] protected UnityEvent<GameObject> _onEffectTriggered = new();

    protected bool _isAttacking;
    protected GameObject _target;
    protected bool _friendlyAttack;

    public bool IsAttacking => _isAttacking;

    public UnityEvent<GameObject> OnAttackOnce => _onAttackOnce;
    public UnityEvent<GameObject> OnAttackStarted => _onAttackStarted;
    public UnityEvent<GameObject> OnAttackStopped => _onAttackStopped;
    public UnityEvent<GameObject> OnEffectTriggered => _onEffectTriggered;

    public virtual void Initialize(float attackDistance, float attackDamage, bool attackIsAOE, float attackEffectPeriod, bool friendlyAttack, Dictionary<EEffectType, float> effectToDurationMap)
    {
        _friendlyAttack = friendlyAttack;
        _attackIsAOE = attackIsAOE;
    }

    public void AttackOnce(GameObject target = null)
    {
        _target = target;
        _onAttackOnce.Invoke(_target);
    }

    public void StartAttack(GameObject target = null)
    {
        if (_isAttacking && target == _target)
        {
            return;
        }

        _target = target;
        _isAttacking = true;
        _onAttackStarted.Invoke(_target);
    }

    public virtual void StopAttack()
    {
        if (!_isAttacking)
        {
            return;
        }

        _isAttacking = false;
        _onAttackStopped.Invoke(_target);
        _target = null;
    }

    public abstract void TriggerEffect();

    protected virtual void Awake()
    {
        if (_autoAttacks)
        {
            StartAttack();
        }
    }
}
