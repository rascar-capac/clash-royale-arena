using System.Collections.Generic;
using UnityEngine;

public class Grid
{
    private readonly int _widthCount;
    private readonly int _heightCount;
    private readonly int _cellSize;
    private readonly Dictionary<TeamManager, LinkedList<Unit>>[,] _cells;
    private float _updateTimer;
    private float _updatePeriod;

    // public int WidthCount => _widthCount;
    // public int HeightCount => _heightCount;
    // public int CellSize => _cellSize;
    // public List<Unit>[,] Cells => _cells;

    public Grid(int widthCount, int heightCount, int cellSize, TeamManager[] teams, float updatePeriod)
    {
        _widthCount = widthCount;
        _heightCount = heightCount;
        _cellSize = cellSize;
        _cells = new Dictionary<TeamManager, LinkedList<Unit>>[_widthCount, _heightCount];
        _updatePeriod = updatePeriod;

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

        Add(unit);
    }

    public void GetAdjacentEnemies(Vector3 unitPosition, (int x, int y) cell, float detectionRadius, TeamManager enemyTeam, List<Unit> adjacentEnemies)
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
                        if ((unit.transform.position - unitPosition).sqrMagnitude < Mathf.Pow(detectionRadius, 2f))
                        {
                            adjacentEnemies.Add(unit);
                        }
                    }
                }
            }
        }
    }

    public void Update()
    {
        CheckUpdateTime();

        foreach (Dictionary<TeamManager, LinkedList<Unit>> cell in _cells)
        {
            foreach (LinkedList<Unit> units in cell.Values)
            {
                foreach (Unit unit in units)
                {
                    unit.TargetAttacker.UpdateAttackDirection();
                }
            }
        }
    }

    private void CheckUpdateTime()
    {
        _updateTimer -= Time.deltaTime;

        while (_updateTimer < 0f)
        {
            foreach (Dictionary<TeamManager, LinkedList<Unit>> cell in _cells)
            {
                foreach (LinkedList<Unit> units in cell.Values)
                {
                    foreach (Unit unit in units)
                    {
                        unit.TargetAttacker.UpdateTarget();
                    }
                }
            }

            _updateTimer += _updatePeriod;
        }
    }
}
