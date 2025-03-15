using UnityEngine;

public class TowersDestroyedGameEndCondition : AGameEndCondition
{
    [SerializeField] private TeamManager _teamManager;
    [SerializeField] private bool _isWinCondition;

    private void TeamManager_OnAllTowersDestroyed()
    {
        OnTrue.Invoke(_isWinCondition);
    }

    private void Awake()
    {
        _teamManager.OnAllTowersDestroyed.AddListener(TeamManager_OnAllTowersDestroyed);
    }
}
