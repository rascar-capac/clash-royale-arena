using System.Collections.Generic;
using UnityEngine;

public class TargetSelector : MonoBehaviour
{
    [SerializeField] private float _detectionRadius = 5f;

    private bool _rushesTower;
    private TeamManager _enemyTeam;
    private Unit _unit;
    private readonly List<Collider> _candidates = new();
    private readonly List<Unit> _unitCandidates = new();

    public float DetectionRadius => _detectionRadius;

    public void Initialize(float detectionRadius, bool rushesTower, TeamManager enemyTeam, Unit unit)
    {
        _detectionRadius = detectionRadius;
        _rushesTower = rushesTower;
        _enemyTeam = enemyTeam;
        _unit = unit;
    }

    public Collider FindTarget()
    {
        _candidates.Clear();
        _candidates.AddRange(_enemyTeam.TowerList);
        _unitCandidates.Clear();

        if (!_rushesTower)
        {
            Game.Instance.Grid.GetAdjacentEnemies(_unit.transform.position, _unit.CellCoordinates, _detectionRadius, _enemyTeam, _unitCandidates);

            foreach (Unit candidate in _unitCandidates)
            {
                _candidates.Add(candidate.Collider);
            }
        }

        return GetClosest(_candidates, transform.position);
    }

    private static Collider GetClosest(IEnumerable<Collider> colliders, Vector3 origin)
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

    // private void OnDrawGizmosSelected()
    // {
    //     if (!Game.HasInstance)
    //     {
    //         return;
    //     }

    //     int depth = 1 + (int)((_detectionRadius - 0.001f) / Game.Instance.Grid.CellSize);

    //     for (int depthIndex = 1; depthIndex <= depth; depthIndex++)
    //     {
    //         for (int widthIndex = -depthIndex; widthIndex <= depthIndex; widthIndex++)
    //         {
    //             for (int heightIndex = -depthIndex; heightIndex <= depthIndex; heightIndex++)
    //             {
    //                 int adjacentCellX = _unit.CellCoordinates.x + widthIndex;
    //                 int adjacentCellY = _unit.CellCoordinates.y + heightIndex;

    //                 if (adjacentCellX > -1 && adjacentCellX < Game.Instance.Grid.WidthCount
    //                     && adjacentCellY > -1 && adjacentCellY < Game.Instance.Grid.HeightCount)
    //                 {
    //                     Gizmos.color = Color.red * new Vector4(1f, 1f, 1f, 0.2f);

    //                     foreach (Unit unit in Game.Instance.Grid.Cells[adjacentCellX, adjacentCellY])
    //                     {
    //                         if (unit.OwningTeam == _enemyTeam)
    //                         {
    //                             Gizmos.color = Color.red;

    //                             break;
    //                         }
    //                     }

    //                     Gizmos.DrawCube(new Vector3(adjacentCellX * Game.Instance.Grid.CellSize + (float)Game.Instance.Grid.CellSize / 2, 0.1f, adjacentCellY * Game.Instance.Grid.CellSize + (float)Game.Instance.Grid.CellSize / 2), new Vector3(Game.Instance.Grid.CellSize, 0.1f, Game.Instance.Grid.CellSize));
    //                 }
    //             }
    //         }
    //     }
    // }
}