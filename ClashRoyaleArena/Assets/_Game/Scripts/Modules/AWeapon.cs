using UnityEngine;
using UnityEngine.Events;

public abstract class AWeapon : MonoBehaviour
{
    [SerializeField] private bool _autoAttacks;
    [Tooltip("Put 0 here to only attack once when triggered.")]
    [SerializeField] private float _attackPeriod = 0f;
    [SerializeField] private Animator _animator;

    [SerializeField] protected UnityEvent _onAttack = new();

    private float _attackTimer;
    private bool _isAttacking;

    public UnityEvent OnAttack => _onAttack;
    public bool IsAttacking => _isAttacking;

    public void AttackOnce()
    {
        DoAttack();
    }

    public void Attack()
    {
        if (_attackPeriod == 0f)
        {
            DoAttack();
        }
        else
        {
            _animator.SetBool("attacking", true);
            _isAttacking = true;
        }
    }

    public void Stop()
    {
        _animator.SetBool("attacking", false);
        _isAttacking = false;
    }

    private void CheckPeriod()
    {
        _attackTimer -= Time.deltaTime;

        if (!_isAttacking)
        {
            _attackTimer = Mathf.Max(0f, _attackTimer);

            return;
        }

        while (_attackTimer < 0f)
        {
            DoAttack();
            _attackTimer += _attackPeriod;
        }
    }

    protected abstract void DoAttack();

    protected virtual void Awake()
    {
        if (_autoAttacks)
        {
            Attack();
        }
    }

    private void Update()
    {
        CheckPeriod();
    }
}
