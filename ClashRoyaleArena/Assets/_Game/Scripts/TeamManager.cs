using System.Collections.Generic;
using UnityEngine;

public class TeamManager : MonoBehaviour
{
    [SerializeField] private List<Collider> _towerList;
    [SerializeField] private TeamManager _enemyTeam;
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private Transform _unitContainer;
    [SerializeField] private ParticleSystem _spawnParticles;

    public List<Unit> Units { get; } = new();
    public List<Collider> TowerList => _towerList;

    public Unit SpawnUnit(UnitData data, Transform container = null)
    {
        Unit unit = Instantiate(_unitPrefab, container == null ? _unitContainer : container);
        unit.Initialize(data, _enemyTeam);

        return unit;
    }

    public void PlaceUnit(Unit unit, Vector3 position)
    {
        unit.transform.position = position;
        unit.transform.SetParent(_unitContainer);
        unit.SetAsDummy(false);

        Instantiate(_spawnParticles, unit.transform.position, Quaternion.identity);
    }
}
