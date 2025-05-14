using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class OverlapDetection : MonoBehaviour
{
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
