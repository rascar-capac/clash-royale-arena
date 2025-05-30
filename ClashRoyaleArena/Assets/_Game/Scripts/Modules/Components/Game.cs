using System.Collections.Generic;
using Rascar.Toolbox;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Game : Singleton<Game>
{
    [SerializeField] private List<AGameEndCondition> _gameEndConditionList;
    [SerializeField] private TeamManager[] _teams;
    [SerializeField] private float _updatePeriod = 0.3f;

    [SerializeField] private UnityEvent _onGameStarted = new();
    [SerializeField] private UnityEvent<bool> _onGameEnded = new();
    [SerializeField] private UnityEvent _onGameTicked = new();

    private Grid _grid;

    public Grid Grid => _grid;

    public UnityEvent OnGameStarted => _onGameStarted;
    public UnityEvent<bool> OnGameEnded => _onGameEnded;
    public UnityEvent OnGameTicked => _onGameTicked;

    public void EndGame(bool gameIsWon)
    {
        _onGameEnded.Invoke(gameIsWon);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        _onGameStarted.Invoke();
    }

    private void GameEndCondition_OnTrue(bool gameIsWon)
    {
        EndGame(gameIsWon);
    }

    protected override void Awake()
    {
        foreach (AGameEndCondition condition in _gameEndConditionList)
        {
            condition.OnTrue.AddListener(GameEndCondition_OnTrue);
        }

        _onGameStarted.Invoke();
        // TODO: improve
        _grid = new(5, 11, 10, FindObjectsByType<TeamManager>(FindObjectsSortMode.None), _updatePeriod);
    }

    private void Update()
    {
        _onGameTicked.Invoke();

        foreach (TeamManager team in _teams)
        {
            team.UpdateUnitCells();
        }

        _grid.Update();
    }
}
