using System.Collections.Generic;
using UnityEngine;

public class Smasher : AWeapon
{
    [SerializeField] private DamageSource _damageSource;

    public override void Initialize(float attackDamage, float attackEffectPeriod, bool friendlyAttack, Dictionary<EEffectType, float> effectToDurationMap)
    {
        base.Initialize(attackDamage, attackEffectPeriod, friendlyAttack, effectToDurationMap);

        _damageSource.DamageAmount = attackDamage;
        _damageSource.DamagePeriod = attackEffectPeriod;
        _damageSource.EffectToDurationMap = effectToDurationMap;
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
            _onEffectTriggered.Invoke(_target);
        }
    }

    public override void StopAttack()
    {
        if (!IsAttacking)
        {
            return;
        }

        _damageSource.TryStopDealingDamage(_target);

        base.StopAttack();
    }
}
