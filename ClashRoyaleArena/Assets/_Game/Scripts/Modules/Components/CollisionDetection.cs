using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CollisionDetection : MonoBehaviour
{
    [SerializeField] private Collider _collider;
    [Tooltip("Leave empty to apply no filter.")]
    [SerializeField] private List<string> _detectedTagList;

    [SerializeField] private UnityEvent<Collision> _onCollisionEntered = new();
    [SerializeField] private UnityEvent<Collision> _onCollisionExited = new();

    public UnityEvent<Collision> OnCollisionEntered => _onCollisionEntered;
    public UnityEvent<Collision> OnCollisionExited => _onCollisionExited;

    private void OnCollisionEnter(Collision collision)
    {
        if (_detectedTagList.Count == 0 || _detectedTagList.Contains(collision.collider.tag))
        {
            _onCollisionEntered.Invoke(collision);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (_detectedTagList.Count == 0 || _detectedTagList.Contains(collision.collider.tag))
        {
            _onCollisionExited.Invoke(collision);
        }
    }

    private void Awake()
    {
        if (_collider == null)
        {
            Debug.LogWarning("No Collider provided.", this);
        }
    }
}
