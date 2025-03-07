using UnityEngine;

public class Bump : MonoBehaviour
{
    [SerializeField] private TargetHolder _targetHolder;
    [SerializeField] private Vector3 _force;
    [SerializeField] private bool _forceIsLocal;
    [SerializeField] private bool _triggersOnAwake;

    private Rigidbody _targetRigidbody;

    public void SetForce(Vector3 force, bool local = false)
    {
        _force = force;
        _forceIsLocal = local;
    }

    public void Trigger()
    {
        Trigger(_force, _forceIsLocal);
    }

    public void Trigger(Vector3 force, bool local = false)
    {
        if (local)
        {
            force = transform.TransformDirection(force);
        }

        if (_targetHolder.Target == null || (_targetRigidbody == null && !_targetHolder.Target.TryGetComponent(out _targetRigidbody)))
        {
            return;
        }

        _targetRigidbody.AddForce(force, ForceMode.Impulse);
    }

    private void Awake()
    {
        if (_targetHolder.Target == null)
        {
            Debug.LogWarning("No target provided.", this);
        }
        else if (!_targetHolder.Target.TryGetComponent(out _targetRigidbody))
        {
            Debug.LogWarning("The target has no rigidbody.", this);
        }

        if (_triggersOnAwake)
        {
            Trigger();
        }
    }
}
