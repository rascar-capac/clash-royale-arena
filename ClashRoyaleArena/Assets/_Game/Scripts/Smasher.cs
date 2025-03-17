using System.Collections.Generic;
using UnityEngine;

public class Smasher : AWeapon
{
    [SerializeField] private DamageSource _damageSource;

    public override void Initialize(float attackDistance, float attackDamage, bool attackIsAOE, float attackEffectPeriod, bool friendlyAttack, TeamManager ownerTeam, Dictionary<EEffectType, float> effectToDurationMap)
    {
        base.Initialize(attackDistance, attackDamage, attackIsAOE, attackEffectPeriod, friendlyAttack, ownerTeam, effectToDurationMap);

        _damageSource.DamageAmount = attackDamage;
        _damageSource.DamagePeriod = attackEffectPeriod;
        _damageSource.DamageRadius = attackDistance;
        _damageSource.TeamToAvoid = friendlyAttack ? null : ownerTeam;
        _damageSource.EffectToDurationMap = effectToDurationMap;
    }

    public override void TriggerEffect()
    {
        if (!_isAttacking)
        {
            return;
        }

        if (_damageSource.TryStartDealingDamage(_attackIsAOE ? null : _target))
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

        _damageSource.TryStopDealingDamage(_attackIsAOE ? null : _target);

        base.StopAttack();
    }
}
