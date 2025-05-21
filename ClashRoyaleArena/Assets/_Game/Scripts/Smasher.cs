using UnityEngine;

public class Smasher : AWeapon
{
    [SerializeField] private DamageSource _damageSource;
    [SerializeField] protected bool _attackIsAOE;

    public override void Initialize(UnitData data, TeamManager ownerTeam)
    {
        base.Initialize(data, ownerTeam);

        _attackIsAOE = data.AttackIsAOE;
        _damageSource.DamageableLayers = data.AttackableLayers;
        _damageSource.DamageAmount = data.AttackDamage;
        _damageSource.DamagePeriod = data.AttackIsAnimationDriven ? 0f : data.AttackPeriod;
        _damageSource.DamageRadius = data.AttackDistance;
        _damageSource.TeamToAvoid = data.FriendlyAttack ? null : ownerTeam;
        _damageSource.EffectToDurationMap = data.EffectToDurationMap;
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
