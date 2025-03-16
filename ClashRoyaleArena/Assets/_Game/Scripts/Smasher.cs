using UnityEngine;

public class Smasher : AWeapon
{
    [SerializeField] private DamageSource _damageSource;

    public override void Initialize(float attackDamage, float attackEffectPeriod, bool friendlyAttack)
    {
        base.Initialize(attackDamage, attackEffectPeriod, friendlyAttack);

        _damageSource.DamageAmount = attackDamage;
        _damageSource.DamagePeriod = attackEffectPeriod;
    }

    public override void TriggerEffect()
    {
        if (!_isAttacking)
        {
            return;
        }

        //plan alternative with collider for AOEs
        if (_damageSource.TryStartDealingDamage(_target))
        {
            _onEffectTriggered.Invoke();
        }
    }
}
