using UnityEngine;

public class Thrower : AWeapon
{
    [SerializeField] private Projectile _projectilePrefab;

    public override void Initialize(UnitData data, TeamManager ownerTeam)
    {
        base.Initialize(data, ownerTeam);
    }

    public override void TriggerEffect()
    {
        if (!_isAttacking)
        {
            return;
        }

        if (_target == null)
        {
            return;
        }

        SpawnProjectile();
    }

    private void SpawnProjectile()
    {
        Projectile projectile = Instantiate(_projectilePrefab, transform.position, Quaternion.identity);
        projectile.Initialize(_data, _ownerTeam, _target);
    }
}
