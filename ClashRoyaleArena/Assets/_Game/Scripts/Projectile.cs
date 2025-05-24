using System.Collections;
using Rascar.Toolbox.Extensions;
using Rascar.Toolbox.Serialization;
using Unity.Mathematics;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private DamageSource _damageSource;
    [SerializeField] private GameObject _visuals;
    [SerializeField] private FloatRange _curveIntensityMinMax = new(5f, 40f);
    [SerializeField] private FloatRange _distanceForCurveMinMax = new(5f, 30f);
    [SerializeField] private ParticleSystem _dustFxPrefab;
    [SerializeField] private ParticleSystem _impactFxPrefab;
    [SerializeField] private bool _impactFxIsOnTheGround;

    private Vector3 _controlSplinePoint;
    private Vector3 _initialSplinePoint;
    private Vector3 _finalSplinePoint;
    private float _trajectoryDuration;
    private UnitData _data;
    private GameObject _target;
    private float _curveIntensity;
    private float _distance;
    private Vector3 _direction;
    private float _elapsedTime;
    private bool _hasReachedTarget;
    private ParticleSystem _impactFx;

    public void Initialize(UnitData data, TeamManager ownerTeam, GameObject target)
    {
        _damageSource.Initialize(data.AttackableLayers, data.ProjectilesDamage,
            data.ProjectilesDamagePeriod, data.ProjectilesDamageRadius, teamToAvoid: data.FriendlyAttack ? null : ownerTeam, data.EffectToDurationMap);

        if (!data.ProjectilesAreAOE)
        {
            _damageSource.SetDamageableTarget(target);
        }

        _data = data;
        _target = target;

        InitializeSpline();
    }

    private void InitializeSpline()
    {
        _initialSplinePoint = transform.position;
        _finalSplinePoint = _target.transform.position.SetY(_initialSplinePoint.y);
        _direction = (_finalSplinePoint - _initialSplinePoint).normalized;
        _distance = Vector3.Distance(_initialSplinePoint, _finalSplinePoint);
        _trajectoryDuration = _distance / _data.ProjectilesMetersPerSecond;
        _curveIntensity = math.remap(_distanceForCurveMinMax.MinValue, _distanceForCurveMinMax.MaxValue, _curveIntensityMinMax.MinValue, _curveIntensityMinMax.MaxValue, _distance);
    }

    private void MoveAlongSpline()
    {
        if (_hasReachedTarget)
        {
            return;
        }

        if (_target == null)
        {
            // TODO: check if update gets called once again after this
            Instantiate(_dustFxPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);

            return;
        }

        _elapsedTime += Time.deltaTime;

        if (_elapsedTime > _trajectoryDuration)
        {
            TriggerImpact();

            return;
        }

        _finalSplinePoint = _target.transform.position.SetY(_initialSplinePoint.y);
        _controlSplinePoint = _initialSplinePoint
            + _data.ProjectilesCurveMultiplier * _curveIntensity * Vector3.up
            + _distance * 0.5f * _direction;

        Vector3 initialToControl = Vector3.Lerp(_initialSplinePoint, _controlSplinePoint, _elapsedTime / _trajectoryDuration);
        Vector3 controlToFinal = Vector3.Lerp(_controlSplinePoint, _finalSplinePoint, _elapsedTime / _trajectoryDuration);
        transform.position = Vector3.Lerp(initialToControl, controlToFinal, _elapsedTime / _trajectoryDuration);
        transform.LookAt(_finalSplinePoint);
    }

    private void TriggerImpact()
    {
        _hasReachedTarget = true;

        // TODO: check if update gets called once again after this
        if (_impactFxPrefab != null)
        {
            Vector3 impactFxPosition = _impactFxIsOnTheGround ? transform.position.SetY(0f) : transform.position;
            _impactFx = Instantiate(_impactFxPrefab, impactFxPosition, Quaternion.identity);
        }

        if (_data.ProjectilesLifetime == 0f)
        {
            _damageSource.TryDealDamageInstant(_data.ProjectilesAreAOE ? null : _target);
            Destroy(gameObject);
        }
        else
        {
            _damageSource.TryStartDealingDamage(_data.ProjectilesAreAOE ? null : _target);
            _visuals.SetActive(false);
            StartCoroutine(DestroyAfterCoroutine(_data.ProjectilesLifetime));
        }
    }

    private IEnumerator DestroyAfterCoroutine(float delay)
    {
        float destroyTime = Time.time + delay;

        while (Time.time < destroyTime)
        {
            yield return null;
        }

        Destroy(gameObject);
        _impactFx.Stop();
    }

    private void Update()
    {
        MoveAlongSpline();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(_controlSplinePoint, 0.1f);

        Gizmos.color = Color.white;
        Vector3 lastPoint = Vector3.zero;

        for (int pointIndex = 0; pointIndex <= 20f; pointIndex++)
        {
            float ratio01 = pointIndex / 20f;
            Vector3 initialToControl = Vector3.Lerp(_initialSplinePoint, _controlSplinePoint, ratio01);
            Vector3 controlToFinal = Vector3.Lerp(_controlSplinePoint, _finalSplinePoint, ratio01);
            Vector3 pointPosition = Vector3.Lerp(initialToControl, controlToFinal, ratio01);

            if (pointIndex > 0)
            {
                Gizmos.DrawLine(lastPoint, pointPosition);
            }

            lastPoint = pointPosition;
        }
    }
}
