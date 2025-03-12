using TMPro;
using UnityEngine;

public class FloatDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Float _data;

    public void RefreshText()
    {
        if (_text != null && _data != null)
        {
            _text.text = _data.Value.ToString();
        }
    }

    private void Data_OnValueChanged(float newValue)
    {
        RefreshText();
    }

    private void Awake()
    {
        if (_text == null)
        {
            Debug.LogWarning("No text provided", this);
        }

        if (_data == null)
        {
            Debug.LogWarning("No value provided", this);
        }
        else
        {
            _data.OnValueChanged.AddListener(Data_OnValueChanged);
        }

        RefreshText();
    }
}
