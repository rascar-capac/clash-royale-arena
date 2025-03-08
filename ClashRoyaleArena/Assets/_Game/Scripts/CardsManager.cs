using System.Collections.Generic;
using UnityEngine;

public class CardsManager : MonoBehaviour
{
    [SerializeField] private List<UnitData> _deckContent;
    [SerializeField] private CardPicker _cardPicker;
    [SerializeField] private TeamManager _playerTeam;
    [SerializeField] private int _handSize;

    public Deck Deck { get; private set; }
    public Hand Hand { get; private set; }
    public CardPicker CardPicker => _cardPicker;

    public void Draw()
    {
        TryDraw();
    }

    public bool TryDraw()
    {
        if (Deck.CanPop() && Hand.CanAdd())
        {
            Hand.Add(Deck.Pop());

            return true;
        }

        return false;
    }

    private void CardPicker_OnCardPlayed(Unit unit, int index, Vector3 position)
    {
        _playerTeam.PlaceUnitInGame(unit, position);
        Hand.Remove(index);
    }

    private void Awake()
    {
        Deck = new(_deckContent);
        Hand = new(_handSize);

        _cardPicker.OnCardPlayed.AddListener(CardPicker_OnCardPlayed);
    }
}
