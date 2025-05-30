using UnityEngine;

public class TestInitializer : MonoBehaviour
{
    [SerializeField] private TeamManager _owningTeam;
    [SerializeField] private TeamManager _enemyTeam;

    private void Start()
    {
        Unit[] units = GetComponentsInChildren<Unit>();

        foreach (Unit unit in units)
        {
            unit.Initialize(null, _owningTeam, _enemyTeam);
            unit.SetAsDummy(false);
            Game.Instance.Grid.Add(unit);
        }
    }
}
