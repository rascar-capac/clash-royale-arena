using UnityEngine;

public class RigidProjectileShooter : AShooter
{
    [SerializeField] private Bump _projectilePrefab;
    [SerializeField] private Transform _projectileContainer;
    [SerializeField] private float _intensity = 5f;

    protected override void Shoot()
    {
        base.Shoot();

        if (_projectilePrefab == null)
        {
            return;
        }

        Vector3 origin = _muzzleFlash != null ? _muzzleFlash.transform.position : transform.position;
        Bump projectile = Instantiate(_projectilePrefab, origin, transform.rotation, _projectileContainer);
        projectile.Trigger(_intensity * transform.forward);

        _onShot.Invoke();
    }

    protected override void Awake()
    {
        base.Awake();

        if (_projectilePrefab == null)
        {
            Debug.LogWarning("No projectile prefab provided.", this);
        }
    }
}
