using UnityEngine;

public class Smasher : AWeapon
{
    [SerializeField] private DamageSource _damageSource;

    public override void Initialize(float attackDamage, bool friendlyAttack)
    {
        base.Initialize(attackDamage, friendlyAttack);

        _damageSource.DamageAmount = attackDamage;
    }

    public override void TriggerEffect()
    {
        if (!_isAttacking)
        {
            return;
        }

        //plan alternative with collider for AOEs
        if (_damageSource.TryDealDamageInstant(_target))
        {
            _onEffectTriggered.Invoke();
        }
    }
}
