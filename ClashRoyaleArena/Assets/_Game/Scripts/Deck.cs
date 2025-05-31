using System.Collections.Generic;
using UnityEngine;

public class Deck
{
    private readonly List<UnitData> _content;
    private UnitData _nextCard;

    public Deck(List<UnitData> content)
    {
        _content = content;
        _nextCard = GetRandom();
    }

    public UnitData PickNextCard()
    {
        UnitData pickedCard = _nextCard;
        _content.Remove(pickedCard);
        _nextCard = GetRandom();

        return pickedCard;
    }

    public void Add(UnitData data)
    {
        _content.Add(data);

        if (!CanPick())
        {
            _nextCard = GetRandom();
        }
    }

    public bool CanPick()
    {
        return _nextCard != null;
    }

    private UnitData GetRandom()
    {
        if (_content.Count == 0)
        {
            return null;
        }

        int randomIndex = Random.Range(0, _content.Count);
        UnitData data = _content[randomIndex];

        return data;
    }
}
