using System.Collections.Generic;
using UnityEngine;

public class Deck
{
    public List<UnitData> Content { get; }

    public Deck(List<UnitData> content)
    {
        Content = content;
        Shuffle();
    }

    public UnitData Pop()
    {
        if (CanPop())
        {
            UnitData data = Content[^1];
            Content.RemoveAt(Content.Count - 1);

            return data;
        }

        return null;
    }

    public bool CanPop()
    {
        return Content.Count > 0;
    }

    private void Shuffle()
    {
        for (int dataIndex = 0; dataIndex < Content.Count; dataIndex++)
        {
            int index = Random.Range(dataIndex, Content.Count);
            (Content[dataIndex], Content[index]) = (Content[index], Content[dataIndex]);
        }
    }
}
