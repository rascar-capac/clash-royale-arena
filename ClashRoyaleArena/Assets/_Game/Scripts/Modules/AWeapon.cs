using UnityEngine;
using UnityEngine.Events;

public abstract class AWeapon : MonoBehaviour
{
    [SerializeField] private bool _autoAttacks;

    [SerializeField] private UnityEvent<GameObject> _onAttackOnce = new();
    [SerializeField] private UnityEvent<GameObject> _onAttackStarted = new();
    [SerializeField] private UnityEvent<GameObject> _onAttackStopped = new();
    [SerializeField] protected UnityEvent<GameObject> _onEffectTriggered = new();

    protected bool _isAttacking;
    protected GameObject _target;
    protected float _attackCooldown;

    private float _cooldownTimer;

    public bool IsAttacking => _isAttacking;

    public UnityEvent<GameObject> OnAttackOnce => _onAttackOnce;
    public UnityEvent<GameObject> OnAttackStarted => _onAttackStarted;
    public UnityEvent<GameObject> OnAttackStopped => _onAttackStopped;
    public UnityEvent<GameObject> OnEffectTriggered => _onEffectTriggered;

    public virtual void Initialize(UnitData data, TeamManager ownerTeam)
    {
        _attackCooldown = data.AttackCooldown;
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

        if (_attackCooldown > 0f)
        {
            _cooldownTimer = -1f;
        }
        else
        {
            _onAttackStarted.Invoke(_target);
        }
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

    private void HandleCooldown()
    {
        if (_attackCooldown == 0f)
        {
            return;
        }

        if (!_isAttacking)
        {
            return;
        }

        if (_cooldownTimer < 0f)
        {
            AttackOnce(_target);
            _cooldownTimer = _attackCooldown;
        }

        _cooldownTimer -= Time.deltaTime;
    }

    public abstract void TriggerEffect();

    protected virtual void Awake()
    {
        if (_autoAttacks)
        {
            StartAttack();
        }
    }

    private void Update()
    {
        HandleCooldown();
    }
}
