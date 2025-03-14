using System.Collections.Generic;
using UnityEngine.Events;

public class UnitGroup
{
    public List<Unit> UnitList { get; } = new();

    public UnityEvent<UnitGroup> OnEmptied { get; } = new();

    public void Add(Unit unit)
    {
        UnitList.Add(unit);

        unit.OnDead.AddListener(UnitDeath_OnDead);
    }

    private void UnitDeath_OnDead(Unit unit)
    {
        UnitList.Remove(unit);

        if (UnitList.Count == 0)
        {
            OnEmptied.Invoke(this);
        }
    }
}
