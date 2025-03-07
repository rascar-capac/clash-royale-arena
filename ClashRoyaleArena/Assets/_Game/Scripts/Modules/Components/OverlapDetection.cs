using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OverlapDetection : MonoBehaviour
{
    [Tooltip("This component will only detect overlaps if either this collider or the ones it will collide with are triggers.")]
    [SerializeField] private Collider _collider;
    [Tooltip("Leave empty to apply no filter.")]
    [SerializeField] private List<string> _detectedTagList;

    [SerializeField] private UnityEvent<Collider> _onOverlapEntered = new();
    [SerializeField] private UnityEvent<Collider> _onOverlapExited = new();

    public UnityEvent<Collider> OnOverlapEntered => _onOverlapEntered;
    public UnityEvent<Collider> OnOverlapExited => _onOverlapExited;

    private void OnTriggerEnter(Collider collider)
    {
        if (_detectedTagList.Count == 0 || _detectedTagList.Contains(collider.tag))
        {
            _onOverlapEntered.Invoke(collider);
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (_detectedTagList.Count == 0 || _detectedTagList.Contains(collider.tag))
        {
            _onOverlapExited.Invoke(collider);
        }
    }
}
