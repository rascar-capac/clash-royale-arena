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
        UnitData randomData = _deckContent[Random.Range(0, _deckContent.Count)];
        Unit unit = _aiTeam.CreateUnit(randomData);
        _aiTeam.PlaceUnitInGameRandomly(unit);
    }

    private void Update()
    {
        CheckIfCanPlay();
    }
}
