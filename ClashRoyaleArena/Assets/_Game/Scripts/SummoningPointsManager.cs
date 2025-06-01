using UnityEngine;
using UnityEngine.Events;

public class SummoningPointsManager : MonoBehaviour
{
    [SerializeField] private FloatInRange _regenerationAsset;
    [SerializeField] private FloatInRange _pointsAsset;
    [SerializeField] private bool _freeMode;

    public UnityEvent<int> OnPointsCountChanged { get; } = new();

    public bool HasEnough(int cost)
    {
        if (_freeMode)
        {
            return true;
        }

        return cost <= _pointsAsset.Value;
    }

    public void Spend(int cost)
    {
        if (_freeMode)
        {
            return;
        }

        _pointsAsset.Value -= cost;
    }

    private void CheckRegenerationTime()
    {
        if (_pointsAsset.Value == _pointsAsset.MaxValue)
        {
            _regenerationAsset.Value = _regenerationAsset.MaxValue;

            return;
        }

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

    private void Awake()
    {
        _pointsAsset.OnValueChanged.AddListener((oldValue, newValue) => OnPointsCountChanged.Invoke((int)newValue));
    }

    private void Update()
    {
        CheckRegenerationTime();
    }
}
