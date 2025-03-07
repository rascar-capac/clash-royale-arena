using System.Collections.Generic;
using UnityEngine;

public class TeamManager : MonoBehaviour
{
    [SerializeField] private List<Collider> _towerList;
    [SerializeField] private TeamManager _enemyTeam;

    public List<Unit> Units { get; } = new();
    public List<Collider> TowerList => _towerList;
    public TeamManager EnemyTeam => _enemyTeam;
}
