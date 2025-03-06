using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Death : MonoBehaviour
{
    [SerializeField] private float _delayInSeconds;
    [SerializeField] private bool _triggersOnAwake;

    [SerializeField] private UnityEvent _onDead = new();

    private WaitForSeconds _wait;

    public UnityEvent OnDead => _onDead;

    public void Trigger()
    {
        StartCoroutine(AutoDestructCoroutine());
    }

    private IEnumerator AutoDestructCoroutine()
    {
        yield return _wait;

        Destroy(gameObject);
        _onDead.Invoke();
    }

    private void Awake()
    {
        _wait = new WaitForSeconds(_delayInSeconds);

        if (_triggersOnAwake)
        {
            Trigger();
        }
    }
}
