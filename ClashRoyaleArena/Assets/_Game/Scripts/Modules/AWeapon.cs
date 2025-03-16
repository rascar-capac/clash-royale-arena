using UnityEngine;
using UnityEngine.Events;

public abstract class AWeapon : MonoBehaviour
{
    [SerializeField] private bool _autoAttacks;

    [SerializeField] private UnityEvent _onAttackOnce = new();
    [SerializeField] private UnityEvent _onAttackStarted = new();
    [SerializeField] private UnityEvent _onAttackStopped = new();
    [SerializeField] protected UnityEvent _onEffectTriggered = new();

    protected bool _isAttacking;
    protected GameObject _target;
    protected float _attackDamage;
    protected bool _friendlyAttack;

    public bool IsAttacking => _isAttacking;

    public UnityEvent OnAttackOnce => _onAttackOnce;
    public UnityEvent OnAttackStarted => _onAttackStarted;
    public UnityEvent OnAttackStopped => _onAttackStopped;
    public UnityEvent OnEffectTriggered => _onEffectTriggered;

    public virtual void Initialize(float attackDamage, bool friendlyAttack)
    {
        _attackDamage = attackDamage;
        _friendlyAttack = friendlyAttack;
    }

    public void AttackOnce(GameObject target = null)
    {
        _target = target;
        _onAttackOnce.Invoke();
    }

    public void StartAttack(GameObject target = null)
    {
        if (_isAttacking && target == _target)
        {
            return;
        }

        _target = target;
        _isAttacking = true;
        _onAttackStarted.Invoke();
    }

    public void StopAttack()
    {
        if (!_isAttacking)
        {
            return;
        }

        _isAttacking = false;
        _onAttackStopped.Invoke();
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
