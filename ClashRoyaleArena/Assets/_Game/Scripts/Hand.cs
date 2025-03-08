using UnityEngine.Events;

public class Hand
{
    public UnitData[] Content { get; }

    public UnityEvent<UnitData, int> OnCardAdded { get; } = new();
    public UnityEvent<int> OnCardRemoved { get; } = new();

    public Hand(int size)
    {
        Content = new UnitData[size];
    }

    public void Add(UnitData unitData)
    {
        for (int dataIndex = 0; dataIndex < Content.Length; dataIndex++)
        {
            if (Content[dataIndex] == null)
            {
                Content[dataIndex] = unitData;
                OnCardAdded.Invoke(unitData, dataIndex);

                return;
            }
        }
    }

    public bool CanAdd()
    {
        foreach (UnitData data in Content)
        {
            if (data == null)
            {
                return true;
            }
        }

        return false;
    }

    public void Remove(int index)
    {
        Content[index] = null;
        OnCardRemoved.Invoke(index);
    }
}
