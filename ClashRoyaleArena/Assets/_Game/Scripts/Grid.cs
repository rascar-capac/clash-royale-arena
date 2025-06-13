using System.Collections.Generic;
using UnityEngine;

public class Grid
{
    private readonly int _widthCount;
    private readonly int _heightCount;
    private readonly int _cellSize;
    private readonly Dictionary<TeamManager, LinkedList<Unit>>[,] _cells;

    // public int WidthCount => _widthCount;
    // public int HeightCount => _heightCount;
    // public int CellSize => _cellSize;
    // public List<Unit>[,] Cells => _cells;

    public Grid(int widthCount, int heightCount, int cellSize, TeamManager[] teams)
    {
        _widthCount = widthCount;
        _heightCount = heightCount;
        _cellSize = cellSize;
        _cells = new Dictionary<TeamManager, LinkedList<Unit>>[_widthCount, _heightCount];

        Clear(teams);
    }

    public void Clear(TeamManager[] teams)
    {
        for (int x = 0; x < _widthCount; x++)
        {
            for (int y = 0; y < _heightCount; y++)
            {
                _cells[x, y] = new();

                foreach (TeamManager team in teams)
                {
                    _cells[x, y].Add(team, new());
                }
            }
        }
    }

    public void Add(Unit unit)
    {
        int cellX = (int)(unit.transform.position.x / _cellSize);
        int cellY = (int)(unit.transform.position.z / _cellSize);

        _cells[cellX, cellY][unit.OwningTeam].AddFirst(unit);

        unit.CellCoordinates = (cellX, cellY);

        unit.OnDead.AddListener(Unit_OnDead);
    }

    public void Move(Unit unit)
    {
        int cellX = (int)(unit.transform.position.x / _cellSize);
        int cellY = (int)(unit.transform.position.z / _cellSize);

        if (unit.CellCoordinates.x == cellX && unit.CellCoordinates.y == cellY)
        {
            return;
        }

        _cells[unit.CellCoordinates.x, unit.CellCoordinates.y][unit.OwningTeam].Remove(unit);
        _cells[cellX, cellY][unit.OwningTeam].AddFirst(unit);
        unit.CellCoordinates = (cellX, cellY);
    }

    public void GetAdjacentEnemies(Vector3 unitPosition, (int x, int y) cell, float detectionRadius, int maxAttackersPerTarget, TeamManager enemyTeam, List<Health> adjacentEnemies)
    {
        int depth = 1 + (int)((detectionRadius - 0.001f) / _cellSize);

        for (int widthIndex = -depth; widthIndex <= depth; widthIndex++)
        {
            for (int heightIndex = -depth; heightIndex <= depth; heightIndex++)
            {
                int nearbyCellX = cell.x + widthIndex;
                int nearbyCellY = cell.y + heightIndex;

                if (nearbyCellX > -1 && nearbyCellX < _widthCount
                    && nearbyCellY > -1 && nearbyCellY < _heightCount)
                {
                    foreach (Unit unit in _cells[nearbyCellX, nearbyCellY][enemyTeam])
                    {
                        if ((unit.transform.position - unitPosition).sqrMagnitude < Mathf.Pow(detectionRadius, 2f)
                            && unit.Health.AttackersCount < maxAttackersPerTarget)
                        {
                            adjacentEnemies.Add(unit.Health);
                        }
                    }
                }
            }
        }
    }

    private void Unit_OnDead(Unit unit)
    {
        _cells[unit.CellCoordinates.x, unit.CellCoordinates.y][unit.OwningTeam].Remove(unit);
    }
}
