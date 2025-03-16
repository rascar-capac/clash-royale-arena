using System.Collections.Generic;
using UnityEngine;

public class Instantiate : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Transform _container;
    [SerializeField] private Transform _positionAnchor;
    [SerializeField] private Vector3 _offset;

    private List<GameObject> _instantiatedObjects = new();

    public Instantiate SetPrefab(GameObject prefab)
    {
        _prefab = prefab;

        return this;
    }

    public Instantiate SetContainer(Transform container)
    {
        _container = container;

        return this;
    }

    public Instantiate SetPositionAnchor(Transform anchor)
    {
        _positionAnchor = anchor;

        return this;
    }

    public Instantiate SetOffset(Vector3 offset)
    {
        _offset = offset;

        return this;
    }

    public void TriggerNoReturn()
    {
        Trigger();
    }

    public GameObject Trigger()
    {
        return TriggerAt(_positionAnchor.position);
    }

    public GameObject TriggerAt(Vector3 position)
    {
        GameObject instance = Instantiate(_prefab, position + _offset, Quaternion.identity, _container);
        _instantiatedObjects.Add(instance);

        return instance;
    }

    public void DestroyLastObject()
    {
        GameObject instance = _instantiatedObjects[^1];
        _instantiatedObjects.Remove(instance);
        Destroy(instance);
    }

    public void DestroyAllObjects()
    {
        for (int instanceIndex = _instantiatedObjects.Count - 1; instanceIndex > -1; instanceIndex--)
        {
            _instantiatedObjects.RemoveAt(instanceIndex);
            Destroy(_instantiatedObjects[instanceIndex]);
        }
    }
}
