using TMPro;
using UnityEngine;

public class FloatDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Float _value;

    public void RefreshText()
    {
        if (_text != null && _value != null)
        {
            _text.text = _value.Value.ToString();
        }
    }

    private void Awake()
    {
        if (_text == null)
        {
            Debug.LogWarning("No text provided", this);
        }

        if (_value == null)
        {
            Debug.LogWarning("No value provided", this);
        }
    }
}
