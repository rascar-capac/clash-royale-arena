using UnityEngine;
using UnityEngine.Events;

public abstract class AWeapon : MonoBehaviour
{
    [SerializeField] private bool _autoAttacks;
    [Tooltip("Put 0 here to only attack once when triggered.")]
    [SerializeField] private UnitAnimatorHandler _animatorHandler;

    [SerializeField] protected UnityEvent _onAttack = new();

    private bool _isAttacking;

    public UnityEvent OnAttack => _onAttack;
    public bool IsAttacking => _isAttacking;

    public void AttackOnce()
    {
        _animatorHandler.Animator.SetTrigger("attackOnce");
    }

    public void StartAttack()
    {
        _animatorHandler.Animator.SetBool("attacking", true);
        _isAttacking = true;
    }

    public void StopAttack()
    {
        _animatorHandler.Animator.SetBool("attacking", false);
        _isAttacking = false;
    }

    public abstract void TriggerEffect();

    private void AnimatorHandler_OnAttackEffectTriggered()
    {
        TriggerEffect();
    }

    protected virtual void Awake()
    {
        _animatorHandler.OnAttackEffectTriggered.AddListener(AnimatorHandler_OnAttackEffectTriggered);
        if (_autoAttacks)
        {
            StartAttack();
        }
    }
}
