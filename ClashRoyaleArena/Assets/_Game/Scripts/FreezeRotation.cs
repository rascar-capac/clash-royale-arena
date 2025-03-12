using Unity.Mathematics;
using UnityEngine;

public class FreezeRotation : MonoBehaviour
{
    [SerializeField] private bool3 _axesToFreeze;

    private Vector3 _initialEulerAngles;

    private void Awake()
    {
        _initialEulerAngles = transform.eulerAngles;
    }

    private void Update()
    {
        Vector3 eulerAngles = transform.eulerAngles;

        if (_axesToFreeze.x)
        {
            eulerAngles.x = _initialEulerAngles.x;
        }
        if (_axesToFreeze.y)
        {
            eulerAngles.y = _initialEulerAngles.y;
        }
        if (_axesToFreeze.z)
        {
            eulerAngles.z = _initialEulerAngles.z;
        }

        transform.eulerAngles = eulerAngles;
    }
}
