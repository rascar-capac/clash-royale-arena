using System.Collections.Generic;

public class Deck
{
    public List<UnitData> Content { get; }

    public Deck(List<UnitData> content)
    {
        Content = content;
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
}
