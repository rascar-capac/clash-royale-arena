using UnityEngine;
using UnityEngine.UI;

public class Gauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private RectTransform _transform;
    [SerializeField] private bool _horizontal = true;
    [SerializeField] private FloatInRange _data;
    [SerializeField] private bool _hidesWhenFull;

    public void SetFill(float amount)
    {
        if (_hidesWhenFull && amount == 1f)
        {
            gameObject.SetActive(false);

            return;
        }

        gameObject.SetActive(true);

        if (_fill != null)
        {
            _fill.fillAmount = amount;
        }
        else if (_transform != null)
        {
            Vector2 anchorMax = _transform.anchorMax;

            if (_horizontal)
            {
                anchorMax.x = amount;
            }
            else
            {
                anchorMax.y = amount;
            }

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
