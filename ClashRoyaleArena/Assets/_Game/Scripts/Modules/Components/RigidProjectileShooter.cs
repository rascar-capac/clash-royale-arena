using UnityEngine;

public class RigidProjectileShooter : AWeapon
{
    [SerializeField] private Bump _projectilePrefab;
    [SerializeField] private Transform _projectileContainer;
    [SerializeField] private float _intensity = 5f;
    [SerializeField] private Transform _projectileOrigin;

    public override void TriggerEffect()
    {
        if (!_isAttacking)
        {
            return;
        }

        if (_projectilePrefab == null)
        {
            return;
        }

        Vector3 origin = _projectileOrigin != null ? _projectileOrigin.transform.position : transform.position;
        Bump projectile = Instantiate(_projectilePrefab, origin, transform.rotation, _projectileContainer);
        projectile.Trigger(_intensity * transform.forward);

        _onEffectTriggered.Invoke(_target);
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
