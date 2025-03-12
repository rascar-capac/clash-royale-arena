using UnityEngine;

public class SummoningPointsManager : MonoBehaviour
{
    [SerializeField] private FloatInRange _regenerationAsset;
    [SerializeField] private FloatInRange _pointsAsset;

    public bool HasEnough(int cost)
    {
        return cost <= _pointsAsset.Value;
    }

    public void Spend(int cost)
    {
        _pointsAsset.Value -= cost;
    }

    private void CheckRegenerationTime()
    {
        float timer = _regenerationAsset.MaxValue - _regenerationAsset.Value;
        timer -= Time.deltaTime;

        while (timer <= 0f)
        {
            RegeneratePoint();
            timer += _regenerationAsset.MaxValue;
        }

        _regenerationAsset.Value = _regenerationAsset.MaxValue - timer;
    }

    private void RegeneratePoint()
    {
        _pointsAsset.Value++;
    }

    private void Update()
    {
        CheckRegenerationTime();
    }
}
