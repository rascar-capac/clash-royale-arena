using UnityEngine;
using UnityEngine.UI;

public class Gauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private RectTransform _transform;
    [SerializeField] private FloatInRange _data;

    public void SetFill(float amount)
    {
        if (_fill != null)
        {
            _fill.fillAmount = amount;
        }
        else if (_transform != null)
        {
            Vector2 anchorMax = _transform.anchorMax;
            anchorMax.x = amount;
            _transform.anchorMax = anchorMax;
        }
    }

    private void Data_OnValueChanged(float newValue, float ratio)
    {
        SetFill(ratio);
    }

    private void Awake()
    {
        if (_data != null)
        {
            _data.OnValueChanged.AddListener(Data_OnValueChanged);

            SetFill(_data.CurrentRatio);
        }
    }
}
