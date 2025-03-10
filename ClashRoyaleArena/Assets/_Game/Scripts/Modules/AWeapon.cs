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

    public bool IsAttacking => _isAttacking;

    public UnityEvent OnAttackOnce => _onAttackOnce;
    public UnityEvent OnAttackStarted => _onAttackStarted;
    public UnityEvent OnAttackStopped => _onAttackStopped;
    public UnityEvent OnEffectTriggered => _onEffectTriggered;

    public void AttackOnce()
    {
        _onAttackOnce.Invoke();
    }

    public void StartAttack()
    {
        _onAttackStarted.Invoke();
        _isAttacking = true;
    }

    public void StopAttack()
    {
        _onAttackStopped.Invoke();
        _isAttacking = false;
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
