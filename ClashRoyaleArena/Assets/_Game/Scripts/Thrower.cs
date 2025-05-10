using System.Collections;
using DG.Tweening;
using Rascar.Toolbox.Collections;
using Rascar.Toolbox.Extensions;
using UnityEngine;

public class Thrower : AWeapon
{
    [SerializeField] private DamageSource _damageSourcePrefab;

    private float _projectilesDamageRadius;
    private float _projectilesDamage;
    private float _projectilesDamagePeriod;
    private bool _projectilesAreAOE;
    private float _projectilesMetersPerSecond;
    private bool _projectilesAreMagnetic;
    private TeamManager _teamToAvoid;
    private SerializableDictionary<EEffectType, float> _effectToDurationMap;

    public override void Initialize(UnitData data, TeamManager ownerTeam)
    {
        base.Initialize(data, ownerTeam);

        _projectilesDamageRadius = data.ProjectilesDamageRadius;
        _projectilesDamage = data.ProjectilesDamage;
        _projectilesDamagePeriod = data.ProjectilesDamagePeriod;
        _projectilesAreAOE = data.ProjectilesAreAOE;
        _projectilesMetersPerSecond = data.ProjectilesMetersPerSecond;
        _projectilesAreMagnetic = data.ProjectilesAreMagnetic;
        _teamToAvoid = data.FriendlyAttack ? null : ownerTeam;
        _effectToDurationMap = data.EffectToDurationMap;
    }

    public override void TriggerEffect()
    {
        // necessary?
        if (!_isAttacking)
        {
            return;
        }

        SpawnProjectile();
    }

    private void SpawnProjectile()
    {
        // the starting position should be the same as the dummy one in the thrower's hand
        DamageSource projectile = Instantiate(_damageSourcePrefab, transform.position, Quaternion.identity);
        projectile.DamageRadius = _projectilesDamageRadius;
        projectile.DamageAmount = _projectilesDamage;
        projectile.DamagePeriod = _projectilesDamagePeriod;
        projectile.TeamToAvoid = _teamToAvoid;
        projectile.EffectToDurationMap = _effectToDurationMap;
        projectile.SetDamageableTarget(_target);

        projectile.TryStartDealingDamage();
        StartCoroutine(MoveProjectileRoutine(projectile, _target.transform));

        projectile.GetComponent<Animator>().enabled = true;
    }

    private IEnumerator MoveProjectileRoutine(DamageSource projectile, Transform target)
    {
        Vector3 direction = (target.position.SetY(projectile.transform.position.y) - projectile.transform.position).normalized;

        float elapsedTime = 0f;

        while (elapsedTime < 5f)
        {
            projectile.transform.position += Time.deltaTime * _projectilesMetersPerSecond * direction;
            projectile.transform.forward = direction;

            yield return null;

            if (projectile == null)
            {
                yield break;
            }

            if (_projectilesAreMagnetic && target != null)
            {
                direction = (target.position.SetY(projectile.transform.position.y) - projectile.transform.position).normalized;
            }

            elapsedTime += Time.deltaTime;
        }

        // ideally it would be when leaving the arena
        Destroy(projectile.gameObject);
    }
}
