using System.Collections;
using UnityEngine;

[RequireComponent(typeof(DamageSource))]
public class HitScanShooter : AWeapon
{
    [Tooltip("Optional.")]
    [SerializeField] private TrailRenderer _bulletTrailPrefab;
    // since we shoot in hitscan, we don't want to target a specific speed, but rather a specific (short) duration
    [SerializeField] private float _trailDuration = 0.2f;
    [Tooltip("Optional.")]
    [SerializeField] private ParticleSystem _collisionExplosionPrefab;
    [SerializeField] private Transform _fxContainer;
    [SerializeField] private DamageSource _damageSource;

    public override void TriggerEffect()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hitInfo))
        {
            GameObject hitObject = hitInfo.collider.gameObject;

            if (!hitObject.TryGetComponent(out Health target))
            {
                return;
            }

            DealDamage(target);

            SpawnBulletTrail(hitInfo.point);
            SpawnCollisionFx(hitInfo);

            _onEffectTriggered.Invoke(_target);
        }
    }

    private void DealDamage(Health target)
    {
        if (_damageSource == null)
        {
            return;
        }

        _damageSource.TryDealDamageInstant(target);
    }

    private void SpawnBulletTrail(Vector3 hitPoint)
    {
        if (_bulletTrailPrefab == null)
        {
            return;
        }

        TrailRenderer bulletTrail = Instantiate(_bulletTrailPrefab, transform.position, Quaternion.identity, _fxContainer);
        StartCoroutine(MoveTrailRoutine(bulletTrail, transform.position, hitPoint));
    }

    private void SpawnCollisionFx(RaycastHit hitInfo)
    {
        if (_collisionExplosionPrefab == null)
        {
            return;
        }

        ParticleSystem collisionExplosion = Instantiate(_collisionExplosionPrefab, hitInfo.point, Quaternion.identity, _fxContainer);
        collisionExplosion.transform.rotation = Quaternion.LookRotation(hitInfo.normal);
    }

    private IEnumerator MoveTrailRoutine(TrailRenderer trail, Vector3 origin, Vector3 destination)
    {
        float elapsedTime = 0f;

        while (elapsedTime < _trailDuration)
        {
            trail.transform.position = Vector3.Lerp(origin, destination, elapsedTime / _trailDuration);
            elapsedTime += Time.deltaTime;

            yield return null;
        }

        trail.transform.position = destination;
    }

    protected override void Awake()
    {
        base.Awake();

        if (_damageSource == null)
        {
            Debug.LogWarning("No DamageSource provided.", this);
        }
    }
}
