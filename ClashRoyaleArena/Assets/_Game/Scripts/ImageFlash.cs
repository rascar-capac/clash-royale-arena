using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ImageFlash : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private Color _color;
    [SerializeField] private float _duration;

    private WaitForSeconds _wait;
    private Color _initialColor;
    private Coroutine _flashRoutine;

    public void SetInitialColor()
    {
        _initialColor = _image.color;
    }

    public void Flash()
    {
        if (_flashRoutine != null)
        {
            StopCoroutine(_flashRoutine);
        }

        _flashRoutine = StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        if (_image == null)
        {
            yield break;
        }

        _image.color = _color;

        yield return _wait;

        _image.color = _initialColor;
    }

    private void Awake()
    {
        if (_image == null)
        {
            Debug.LogWarning("No image provided.", this);
        }

        _wait = new WaitForSeconds(_duration);
    }
}
