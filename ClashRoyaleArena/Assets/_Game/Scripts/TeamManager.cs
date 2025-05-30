using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.UI;

public class TeamManager : MonoBehaviour
{
    [SerializeField] private List<Collider> _towerList;
    [SerializeField] private List<Image> _towerGaugeList;
    [SerializeField] private TeamManager _enemyTeam;
    [SerializeField] private Transform _unitContainer;
    [SerializeField] private ParticleSystem _spawnParticles;
    [SerializeField] private NavMeshSurface _navMeshSurface;
    [SerializeField] private MeshFilter _spawnZone;
    [SerializeField] private float _zForward;
    [SerializeField] private Color _teamColor;

    private List<UnitGroup> _unitGroupList = new();
    private Bounds _spawnZoneBounds;

    public IEnumerable<Collider> TowerList => _towerList;
    public Color TeamColor => _teamColor;

    public UnityEvent OnAllTowersDestroyed { get; } = new();

    public void UpdateUnitCells()
    {
        foreach (UnitGroup group in _unitGroupList)
        {
            foreach (Unit unit in group.UnitList)
            {
                Game.Instance.Grid.Move(unit);
            }
        }
    }

    public void SpawnUnitGroupInArena(UnitData data, Vector3 position)
    {
        UnitGroup group = new();

        for (int unitIndex = 0; unitIndex < data.UnitCount; unitIndex++)
        {
            Unit unit = SpawnUnitInArena(data, position);
            group.Add(unit);
        }

        _unitGroupList.Add(group);
        group.OnEmptied.AddListener(UnitGroup_OnEmptied);
    }

    public void SpawnUnitGroupAtRandomPosition(UnitData data)
    {
        Vector3 randomPosition = new(
            Random.Range(_spawnZoneBounds.min.x, _spawnZoneBounds.max.x),
            0f,
            Random.Range(_spawnZoneBounds.min.z, _spawnZoneBounds.max.z)
        );

        SpawnUnitGroupInArena(data, randomPosition);
    }

    public Unit CreateDummyUnit(UnitData data)
    {
        Unit unit = Instantiate(data.UnitPrefab, _unitContainer);
        unit.Initialize(data, this, _enemyTeam);
        unit.SetAsDummy(true);

        return unit;
    }

    public bool TryGetProjectedPositionInSpawnArea(Vector3 position, out Vector3 projectedPosition, bool forcesProjection = false)
    {
        bool positionIsInXZSpawnArea =
            position.x > _spawnZoneBounds.min.x
            && position.x < _spawnZoneBounds.max.x
            && position.z > _spawnZoneBounds.min.z
            && position.z < _spawnZoneBounds.max.z;

        if (positionIsInXZSpawnArea)
        {
            position.y = _navMeshSurface.transform.position.y;
            projectedPosition = position;

            return true;
        }

        if (forcesProjection)
        {
            projectedPosition = _spawnZoneBounds.ClosestPoint(position);
            projectedPosition.y = _navMeshSurface.transform.position.y;

            return true;
        }

        projectedPosition = Vector3.zero;

        return false;
    }

    private Unit SpawnUnitInArena(UnitData data, Vector3 groupCenter)
    {
        Vector2 randomPosition2D = Random.insideUnitCircle * data.SpawnSpreadRadius;
        Vector3 randomPosition = groupCenter + new Vector3(randomPosition2D.x, 0f, randomPosition2D.y);

        Vector3 spawnPosition = GetClosestSpawnPosition(randomPosition);
        Quaternion rotation = Quaternion.LookRotation(Vector3.forward * _zForward);

        Unit unit = Instantiate(data.UnitPrefab, spawnPosition, rotation, _unitContainer);
        unit.Initialize(data, this, _enemyTeam);
        unit.SetAsDummy(false);

        Instantiate(_spawnParticles, unit.transform.position, Quaternion.identity);

        Game.Instance.Grid.Add(unit);

        return unit;
    }

    private Vector3 GetClosestSpawnPosition(Vector3 sourcePosition)
    {
        TryGetProjectedPositionInSpawnArea(sourcePosition, out Vector3 spawnPosition, forcesProjection: true);
        NavMesh.SamplePosition(spawnPosition, out NavMeshHit hit, 5f, ~0);

        return hit.position;
    }

    private void UnitGroup_OnEmptied(UnitGroup group)
    {
        _unitGroupList.Remove(group);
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

        foreach (Image towerGauge in _towerGaugeList)
        {
            towerGauge.color = _teamColor;
            towerGauge.GetComponent<ImageFlash>().SetInitialColor();
        }

        foreach (Collider tower in _towerList)
        {
            //find better
            tower.GetComponent<Death>().OnDead.AddListener(() =>
            {
                _towerList.Remove(tower);

                if (_towerList.Count == 0)
                {
                    OnAllTowersDestroyed.Invoke();
                }
            });
        }
    }
}
