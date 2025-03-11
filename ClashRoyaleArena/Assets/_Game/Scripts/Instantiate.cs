using UnityEngine;

public class Instantiate : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Transform _container;
    [SerializeField] private Transform _positionAnchor;
    [SerializeField] private Vector3 _offset;

    public void Trigger()
    {
        Instantiate(_prefab, _positionAnchor.position + _offset, Quaternion.identity, _container);
    }

    public void TriggerAt(Vector3 position)
    {
        Instantiate(_prefab, position, Quaternion.identity, _container);
    }

    public void TriggerAt(Transform anchor)
    {
        TriggerAt(anchor.position);
    }
}
