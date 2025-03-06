using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TargetSelector : MonoBehaviour
{
    [SerializeField] private float _detectionRadius = 5f;

    private TeamManager _enemyTeam;
    private Collider[] _colliders;

    public void Initialize(TeamManager enemyTeam)
    {
        _enemyTeam = enemyTeam;
    }

    public Collider FindTarget()
    {
        _colliders = new Collider[20];

        Collider target = null;

        if (Physics.OverlapSphereNonAlloc(transform.position, _detectionRadius, _colliders) > 0)
        {
            target = GetClosest(_colliders.Where(collider => collider != null && _enemyTeam.Units.Any(unit => unit.gameObject == collider.gameObject)));
        }

        if (target == null)
        {
            target = GetClosest(_enemyTeam.TowerList);
        }

        return target;
    }

    public Collider GetClosest(IEnumerable<Collider> colliders)
    {
        float minSqrDistance = float.MaxValue;
        Collider closest = null;

        foreach (Collider collider in colliders)
        {
            float sqrDistance = (collider.transform.position - transform.position).sqrMagnitude;

            if (sqrDistance < minSqrDistance)
            {
                minSqrDistance = sqrDistance;
                closest = collider;
            }
        }

        return closest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }
}
