using System.Collections.Generic;
using UnityEngine;

public class TargetSelector : MonoBehaviour
{
    [SerializeField] private float _detectionRadius = 5f;

    private bool _rushesTower;
    private int _maxAttackersPerTarget;
    private TeamManager _enemyTeam;
    private Unit _unit;
    private readonly List<Health> _candidates = new();

    public float DetectionRadius => _detectionRadius;

    public void Initialize(float detectionRadius, bool rushesTower, int maxAttackersPerTarget, TeamManager enemyTeam, Unit unit)
    {
        _detectionRadius = detectionRadius;
        _rushesTower = rushesTower;
        _maxAttackersPerTarget = maxAttackersPerTarget;
        _enemyTeam = enemyTeam;
        _unit = unit;
    }

    public Health FindTarget()
    {
        _candidates.Clear();

        if (!_rushesTower)
        {
            Game.Instance.Grid.GetAdjacentEnemies(_unit.transform.position, _unit.CellCoordinates, _detectionRadius, _maxAttackersPerTarget, _enemyTeam, _candidates);
        }

        _candidates.AddRange(_enemyTeam.TowerList);

        return GetClosest(_candidates, transform.position);
    }

    private Health GetClosest(IEnumerable<Health> targets, Vector3 origin)
    {
        float minSqrDistance = float.MaxValue;
        Health closest = null;

        foreach (Health target in targets)
        {
            float sqrDistance = (target.transform.position - origin).sqrMagnitude;

            if (sqrDistance < minSqrDistance)
            {
                minSqrDistance = sqrDistance;
                closest = target;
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