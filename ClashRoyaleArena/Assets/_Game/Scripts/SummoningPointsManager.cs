using UnityEngine;
using UnityEngine.Events;

public class SummoningPointsManager : MonoBehaviour
{
    [SerializeField] private int _initialCount;
    [SerializeField] private float _regenerationPeriod;
    [SerializeField] private int _maxCount;

    private int _currentCount;
    private float _regenerationTimer;

    public UnityEvent<int> OnPointRegenerated { get; } = new();

    public bool HasEnough(int cost)
    {
        return cost <= _currentCount;
    }

    public void Spend(int cost)
    {
        if (!HasEnough(cost))
        {
            return;
        }

        _currentCount -= cost;
    }

    public float GetRegenerationRatio()
    {
        return Mathf.Clamp01(_regenerationTimer / _regenerationPeriod);
    }

    private void CheckRegenerationTime()
    {
        _regenerationTimer -= Time.deltaTime;

        while (_regenerationTimer <= 0f)
        {
            RegeneratePoint();
            _regenerationTimer += _regenerationPeriod;
        }
    }

    private void RegeneratePoint()
    {
        int oldCount = _currentCount;
        _currentCount = (int)Mathf.Max(0f, _currentCount + 1);

        if (_currentCount != oldCount)
        {
            OnPointRegenerated.Invoke(_currentCount);
        }
    }

    private void Update()
    {
        CheckRegenerationTime();
    }
}
