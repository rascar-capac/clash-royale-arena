using System.Collections;
using Rascar.Toolbox.Collections;
using Rascar.Toolbox.Extensions;
using UnityEngine;

public class Thrower : AWeapon
{
    [SerializeField] private DamageSource _damageSourcePrefab;
    [SerializeField] private ParticleSystem _dustFxPrefab;

    private float _projectilesDamageRadius;
    private float _projectilesDamage;
    private float _projectilesDamagePeriod;
    private bool _projectilesAreAOE;
    private float _projectilesMetersPerSecond;
    private float _projectilesCurveIntensity;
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
        _projectilesCurveIntensity = data.ProjectilesCurveIntensity;
        _teamToAvoid = data.FriendlyAttack ? null : ownerTeam;
        _effectToDurationMap = data.EffectToDurationMap;
    }

    public override void TriggerEffect()
    {
        if (!_isAttacking)
        {
            return;
        }

        SpawnProjectile();
    }

    private void SpawnProjectile()
    {
        DamageSource projectile = Instantiate(_damageSourcePrefab, transform.position, Quaternion.identity);
        projectile.DamageRadius = _projectilesDamageRadius;
        projectile.DamageAmount = _projectilesDamage;
        projectile.DamagePeriod = _projectilesDamagePeriod;
        projectile.TeamToAvoid = _teamToAvoid;
        projectile.EffectToDurationMap = _effectToDurationMap;

        if (!_projectilesAreAOE)
        {
            projectile.SetDamageableTarget(_target);
        }

        StartCoroutine(MoveProjectileRoutine(projectile, _target.transform));
    }

    private IEnumerator MoveProjectileRoutine(DamageSource projectile, Transform target)
    {
        Vector3 initialPosition = projectile.transform.position;
        Vector3 targetPosition = target.position.SetY(initialPosition.y);
        Vector3 direction = (targetPosition - projectile.transform.position).normalized;
        float distance = Vector3.Distance(initialPosition, targetPosition);
        float trajectoryDuration = distance / _projectilesMetersPerSecond;
        Vector3 splineControlPoint = initialPosition + Vector3.up * _projectilesCurveIntensity + direction * distance / 2f;

        float elapsedTime = 0f;

        while (elapsedTime < trajectoryDuration)
        {
            if (projectile == null)
            {
                break;
            }

            if (target == null)
            {
                break;
            }

            targetPosition = target.position.SetY(initialPosition.y);
            direction = (targetPosition - projectile.transform.position).normalized;

            projectile.transform.position = Vector3.Lerp(Vector3.Lerp(initialPosition, splineControlPoint, elapsedTime / trajectoryDuration), targetPosition, elapsedTime / trajectoryDuration);
            projectile.transform.forward = direction;

            yield return null;

            elapsedTime += Time.deltaTime;
        }

        if (projectile != null)
        {
            Instantiate(_dustFxPrefab, projectile.transform.position, Quaternion.identity);
            Destroy(projectile.gameObject);
        }
    }
}
