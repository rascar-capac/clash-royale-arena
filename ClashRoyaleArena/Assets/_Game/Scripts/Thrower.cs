using UnityEngine;

public class Thrower : AWeapon
{
    [SerializeField] private Projectile _projectilePrefab;

    private UnitData _data;
    private TeamManager _ownerTeam;

    public override void Initialize(UnitData data, TeamManager ownerTeam)
    {
        base.Initialize(data, ownerTeam);

        _data = data;
        _ownerTeam = ownerTeam;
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
        Projectile projectile = Instantiate(_projectilePrefab, transform.position, Quaternion.identity);
        projectile.Initialize(_data, _ownerTeam, _target);
    }
}
