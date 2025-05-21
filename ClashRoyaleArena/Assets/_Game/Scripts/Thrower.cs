using System.Collections;
using Rascar.Toolbox.Collections;
using Rascar.Toolbox.Extensions;
using Rascar.Toolbox.Serialization;
using Unity.Mathematics;
using UnityEngine;

public class Thrower : AWeapon
{
    [SerializeField] private DamageSource _damageSourcePrefab;
    [SerializeField] private ParticleSystem _dustFxPrefab;
    [SerializeField] private FloatRange _curveIntensityMinMax = new(5f, 40f);
    [SerializeField] private FloatRange _distanceForCurveMinMax = new(5f, 30f);

    private LayerMask _projectilesDamageableLayers;
    private float _projectilesDamageRadius;
    private float _projectilesDamage;
    private float _projectilesDamagePeriod;
    private bool _projectilesAreAOE;
    private float _projectilesMetersPerSecond;
    private float _projectilesCurveMultiplier;
    private TeamManager _teamToAvoid;
    private SerializableDictionary<EEffectType, float> _effectToDurationMap;

    //debug
    private DamageSource _visibleSplineProjectile;
    private Vector3 _controlSplinePoint;
    private Vector3 _initialSplinePoint;
    private Vector3 _finalSplinePoint;

    public override void Initialize(UnitData data, TeamManager ownerTeam)
    {
        base.Initialize(data, ownerTeam);

        _projectilesDamageableLayers = data.AttackableLayers;
        _projectilesDamageRadius = data.ProjectilesDamageRadius;
        _projectilesDamage = data.ProjectilesDamage;
        _projectilesDamagePeriod = data.ProjectilesDamagePeriod;
        _projectilesAreAOE = data.ProjectilesAreAOE;
        _projectilesMetersPerSecond = data.ProjectilesMetersPerSecond;
        _projectilesCurveMultiplier = data.ProjectilesCurveMultiplier;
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
        projectile.DamageableLayers = _projectilesDamageableLayers;
        projectile.DamageRadius = _projectilesDamageRadius;
        projectile.DamageAmount = _projectilesDamage;
        projectile.DamagePeriod = _projectilesDamagePeriod;
        projectile.TeamToAvoid = _teamToAvoid;
        projectile.EffectToDurationMap = _effectToDurationMap;

        if (!_projectilesAreAOE)
        {
            projectile.SetDamageableTarget(_target);
        }

        _visibleSplineProjectile = projectile;
        StartCoroutine(MoveProjectileRoutine(projectile, _target.transform));
    }

    private IEnumerator MoveProjectileRoutine(DamageSource projectile, Transform target)
    {
        Vector3 initialSplinePoint = projectile.transform.position;
        Vector3 finalSplinePoint = target.position.SetY(initialSplinePoint.y);
        Vector3 direction = (finalSplinePoint - initialSplinePoint).normalized;
        Vector3 controlSplinePoint;
        float distance = Vector3.Distance(initialSplinePoint, finalSplinePoint);
        float trajectoryDuration = distance / _projectilesMetersPerSecond;
        float curveIntensity = math.remap(_distanceForCurveMinMax.MinValue, _distanceForCurveMinMax.MaxValue, _curveIntensityMinMax.MinValue, _curveIntensityMinMax.MaxValue, distance);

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

            finalSplinePoint = target.position.SetY(initialSplinePoint.y);
            controlSplinePoint = initialSplinePoint
                + _projectilesCurveMultiplier * curveIntensity * Vector3.up
                + distance * Mathf.Lerp(1f, 0.5f, _projectilesCurveMultiplier) * direction;

            projectile.transform.position = Vector3.Lerp(Vector3.Lerp(initialSplinePoint, controlSplinePoint, elapsedTime / trajectoryDuration), finalSplinePoint, elapsedTime / trajectoryDuration);
            projectile.transform.LookAt(finalSplinePoint);

            if (projectile == _visibleSplineProjectile)
            {
                _initialSplinePoint = initialSplinePoint;
                _finalSplinePoint = finalSplinePoint;
                _controlSplinePoint = controlSplinePoint;
            }

            yield return null;

            elapsedTime += Time.deltaTime;
        }

        if (projectile != null)
        {
            Instantiate(_dustFxPrefab, projectile.transform.position, Quaternion.identity);
            Destroy(projectile.gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        if (!IsAttacking)
        {
            return;
        }

        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(_controlSplinePoint, 0.1f);

        Gizmos.color = Color.white;
        Vector3 lastPoint = Vector3.zero;

        for (int pointIndex = 0; pointIndex <= 20f; pointIndex++)
        {
            float ratio01 = pointIndex / 20f;
            Vector3 pointPosition = Vector3.Lerp(Vector3.Lerp(_initialSplinePoint, _controlSplinePoint, ratio01), _finalSplinePoint, ratio01);

            if (pointIndex > 0)
            {
                Gizmos.DrawLine(lastPoint, pointPosition);
            }

            lastPoint = pointPosition;
        }
    }
}
