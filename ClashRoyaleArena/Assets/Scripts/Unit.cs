using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private TargetSelector _targetSelector;

    public void Initialize(TeamManager enemyTeam)
    {
        _targetSelector.Initialize(enemyTeam);
    }
}