using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class TeamManager : MonoBehaviour
{
    [SerializeField] private List<Collider> _towerList;
    [SerializeField] private TeamManager _enemyTeam;
    [SerializeField] private Transform _unitContainer;
    [SerializeField] private ParticleSystem _spawnParticles;
    [SerializeField] private NavMeshSurface _navMeshSurface;
    [SerializeField] private MeshFilter _spawnZone;

    private Bounds _spawnZoneBounds;

    public List<Unit> Units { get; } = new();
    public List<Collider> TowerList => _towerList;

    public Unit CreateUnit(UnitData data, Transform container = null)
    {
        Unit unit = Instantiate(data.UnitPrefab, container);
        unit.Initialize(data, _enemyTeam);

        return unit;
    }

    public void PlaceUnitInGame(Unit unit, Vector3 position)
    {
        unit.transform.SetParent(_unitContainer, false);
        unit.transform.position = position;
        unit.SetAsDummy(false);

        Units.Add(unit);
        //find better
        unit.GetComponent<Death>().OnDead.AddListener(() => Units.Remove(unit));

        Instantiate(_spawnParticles, unit.transform.position, Quaternion.identity);
    }

    public void PlaceUnitInGameRandomly(Unit unit)
    {
        Vector3 randomPosition = new(
            Random.Range(_spawnZoneBounds.min.x, _spawnZoneBounds.max.x),
            0f,
            Random.Range(_spawnZoneBounds.min.z, _spawnZoneBounds.max.z)
        );

        if (TryGetClosestSpawnPosition(randomPosition, out Vector3 navMeshPosition))
        {
            PlaceUnitInGame(unit, navMeshPosition);
        }
        else
        {
            PlaceUnitInGame(unit, randomPosition);
        }
    }

    public bool TryGetClosestSpawnPosition(Vector3 sourcePosition, out Vector3 navMeshPosition)
    {
        bool positionIsInXZSpawnArea =
            sourcePosition.x > _spawnZoneBounds.min.x
            && sourcePosition.x < _spawnZoneBounds.max.x
            && sourcePosition.z > _spawnZoneBounds.min.z
            && sourcePosition.z < _spawnZoneBounds.max.z;

        sourcePosition.y = _navMeshSurface.transform.position.y;

        if (positionIsInXZSpawnArea && NavMesh.SamplePosition(sourcePosition, out NavMeshHit hit, 5f, ~0))
        {
            navMeshPosition = hit.position;

            return true;
        }

        navMeshPosition = Vector3.zero;

        return false;
    }

    private void Awake()
    {
        _spawnZoneBounds = _spawnZone.mesh.bounds;
        _spawnZoneBounds.center = _spawnZone.transform.position;
        _spawnZoneBounds.size = new Vector3(
            _spawnZoneBounds.size.x * _spawnZone.transform.localScale.x,
            _spawnZoneBounds.size.z * _spawnZone.transform.localScale.z,
            _spawnZoneBounds.size.y * _spawnZone.transform.localScale.y
        );

        foreach (Collider tower in _towerList)
        {
            //find better
            tower.GetComponent<Death>().OnDead.AddListener(() => _towerList.Remove(tower));
        }
    }
}
