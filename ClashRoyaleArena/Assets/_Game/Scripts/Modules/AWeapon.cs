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
    protected UnitData _data;
    protected TeamManager _ownerTeam;

    private float _attackTimer;

    public bool IsAttacking => _isAttacking;

    public UnityEvent<GameObject> OnAttackOnce => _onAttackOnce;
    public UnityEvent<GameObject> OnAttackStarted => _onAttackStarted;
    public UnityEvent<GameObject> OnAttackStopped => _onAttackStopped;
    public UnityEvent<GameObject> OnEffectTriggered => _onEffectTriggered;

    public virtual void Initialize(UnitData data, TeamManager ownerTeam)
    {
        _data = data;
        _ownerTeam = ownerTeam;
        _attackTimer = -1f;
    }

    public void StartAttack(GameObject target = null)
    {
        if (_isAttacking && target == _target)
        {
            return;
        }

        _target = target;
        _isAttacking = true;

        if (!_data.AttackIsAnimationDriven)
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

    private void HandleAttackTimer()
    {
        if (!_data.AttackIsAnimationDriven)
        {
            return;
        }

        if (_isAttacking && _attackTimer < 0f)
        {
            _onAttackOnce.Invoke(_target);
            _attackTimer = _data.AttackPeriod;
        }

        _attackTimer -= Time.deltaTime;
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
        HandleAttackTimer();
    }
}
