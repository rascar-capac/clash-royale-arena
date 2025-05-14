using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class CollisionDetection : MonoBehaviour
{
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
}
