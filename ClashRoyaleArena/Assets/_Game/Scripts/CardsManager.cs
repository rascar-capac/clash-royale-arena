using System.Collections.Generic;
using UnityEngine;

public class CardsManager : MonoBehaviour
{
    [SerializeField] private List<UnitData> _deckContent;
    [SerializeField] private CardPicker _cardPicker;
    [SerializeField] private TeamManager _playerTeam;
    [SerializeField] private int _handSize;
    [SerializeField] private SummoningPointsManager _summoningPointsManager;

    private Deck _deck;
    private Hand _hand;

    public Deck Deck
    {
        get
        {
            if (_deck == null)
            {
                _deck = new(_deckContent);
            }

            return _deck;
        }
    }
    public Hand Hand
    {
        get
        {
            if (_hand == null)
            {
                _hand = new(_handSize);
            }

            return _hand;
        }
    }
    public CardPicker CardPicker => _cardPicker;
    public SummoningPointsManager SummoningPointsManager => _summoningPointsManager;

    public bool TryDraw(int count)
    {
        for (int drawIndex = 0; drawIndex < count; drawIndex++)
        {
            if (!TryDraw())
            {
                return false;
            }
        }

        return true;
    }

    public bool TryDraw()
    {
        if (Deck.CanPick() && Hand.CanAdd())
        {
            Hand.Add(Deck.PickNextCard());

            return true;
        }

        return false;
    }

    private void CardPicker_OnCardPlayed(UnitData data, int index, Vector3 position)
    {
        _summoningPointsManager.Spend(data.SummoningCost);
        _playerTeam.SpawnUnitGroupInArena(data, position);
        UnitData cardPlayed = Hand.Content[index];
        Hand.Remove(index);
        Deck.Add(cardPlayed);
        TryDraw();
    }

    private void Awake()
    {
        _cardPicker.OnCardPlayed.AddListener(CardPicker_OnCardPlayed);
    }

    private void Start()
    {
        TryDraw(_handSize);
    }
}
