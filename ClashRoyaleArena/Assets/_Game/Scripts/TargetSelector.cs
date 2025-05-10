using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TargetSelector : MonoBehaviour
{
    [SerializeField] private float _detectionRadius = 5f;

    private TeamManager _enemyTeam;
    private Collider[] _colliders;

    public float DetectionRadius => _detectionRadius;

    public void Initialize(float detectionRadius, TeamManager enemyTeam)
    {
        _detectionRadius = detectionRadius;
        _enemyTeam = enemyTeam;
    }

    public Collider FindTarget()
    {
        _colliders = new Collider[100];

        if (Physics.OverlapSphereNonAlloc(transform.position, _detectionRadius, _colliders, LayerMask.GetMask("Unit", "Tower")) > 0)
        {
            return GetClosest(_colliders.Where(collider => collider != null && _enemyTeam.Units.Any(unit => unit.gameObject == collider.gameObject)), transform.position);
        }

        return null;
    }

    public static Collider GetClosest(IEnumerable<Collider> colliders, Vector3 origin)
    {
        float minSqrDistance = float.MaxValue;
        Collider closest = null;

        foreach (Collider collider in colliders)
        {
            float sqrDistance = (collider.transform.position - origin).sqrMagnitude;

            if (sqrDistance < minSqrDistance)
            {
                minSqrDistance = sqrDistance;
                closest = collider;
            }
        }

        return closest;
    }
}
