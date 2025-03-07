using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private TargetAttacker _targetAttacker;

    public void Initialize(TeamManager enemyTeam)
    {
        _targetAttacker.Initialize(enemyTeam);
    }
}