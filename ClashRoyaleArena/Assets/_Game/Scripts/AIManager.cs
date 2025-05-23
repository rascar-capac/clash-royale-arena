using System.Collections.Generic;
using UnityEngine;

public class AIManager : MonoBehaviour
{
    [SerializeField] private List<UnitData> _deckContent;
    [SerializeField] private TeamManager _aiTeam;
    [SerializeField] private float _cardPlayedPeriod;

    private float _timer;

    public Deck Deck { get; private set; }

    private void CheckIfCanPlay()
    {
        _timer -= Time.deltaTime;

        while (_timer < 0f)
        {
            PlayCard();
            _timer += _cardPlayedPeriod;
        }
    }

    private void PlayCard()
    {
        if (_deckContent.Count == 0)
        {
            return;
        }

        UnitData randomData = _deckContent[Random.Range(0, _deckContent.Count)];
        _aiTeam.SpawnUnitGroupAtRandomPosition(randomData);
    }

    private void Update()
    {
        CheckIfCanPlay();
    }
}
