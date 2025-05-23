using UnityEngine;

public class Smasher : AWeapon
{
    [SerializeField] private DamageSource _damageSource;

    public override void Initialize(UnitData data, TeamManager ownerTeam)
    {
        base.Initialize(data, ownerTeam);

        _damageSource.Initialize(_data.AttackableLayers, _data.AttackDamage, _data.AttackIsAnimationDriven ? 0f : _data.AttackPeriod,
            _data.AttackDistance, teamToAvoid: _data.FriendlyAttack ? null : _ownerTeam, _data.EffectToDurationMap);
    }

    public override void TriggerEffect()
    {
        if (!_isAttacking)
        {
            return;
        }

        if (_damageSource.TryStartDealingDamage(_data.AttackIsAOE ? null : _target))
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

        _damageSource.TryStopDealingDamage(_data.AttackIsAOE ? null : _target);

        base.StopAttack();
    }
}
