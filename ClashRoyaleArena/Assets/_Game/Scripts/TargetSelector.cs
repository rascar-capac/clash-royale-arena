using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TargetSelector : MonoBehaviour
{
    [SerializeField] private float _detectionRadius = 5f;
    [SerializeField] private LayerMask _detectedLayers = ~0;
    [SerializeField] private SphereCollider _sphereCollider;

    private TeamManager _enemyTeam;
    private readonly List<Collider> _enemyUnitsInRange = new();

    public float DetectionRadius => _detectionRadius;

    public void Initialize(float detectionRadius, LayerMask detectedLayers, TeamManager enemyTeam)
    {
        _detectionRadius = detectionRadius;
        _detectedLayers = detectedLayers;
        _enemyTeam = enemyTeam;
        _sphereCollider.radius = _detectionRadius;
    }

    public Collider FindTarget()
    {
        return GetClosest(_enemyUnitsInRange, transform.position);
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

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.TryGetComponent(out Unit unit) && unit.OwningTeam == _enemyTeam)
        {
            _enemyUnitsInRange.Add(collider);
            unit.OnDead.AddListener(Unit_OnDead);
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.TryGetComponent(out Unit unit) && unit.OwningTeam == _enemyTeam)
        {
            _enemyUnitsInRange.Remove(collider);
            unit.OnDead.RemoveListener(Unit_OnDead);
        }
    }

    private void Unit_OnDead(Unit unit)
    {
        _enemyUnitsInRange.Remove(unit.GetComponent<Collider>());
        unit.OnDead.RemoveListener(Unit_OnDead);
    }
}
