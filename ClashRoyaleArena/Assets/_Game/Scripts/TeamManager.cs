using System.Collections.Generic;
using UnityEngine;

public class TeamManager : MonoBehaviour
{
    [SerializeField] private List<Unit> _units;
    [SerializeField] private List<Collider> _towerList;
    [SerializeField] private TeamManager _enemyTeam;

    public List<Unit> Units => _units;
    public List<Collider> TowerList => _towerList;

    private void Awake()
    {
        foreach (Unit unit in _units)
        {
            unit.Initialize(_enemyTeam);
        }
    }
}
