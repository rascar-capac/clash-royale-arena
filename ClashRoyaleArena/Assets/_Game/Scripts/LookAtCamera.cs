using Unity.Mathematics;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private bool3 _axesToAlign;

    private void Awake()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
        }
    }

    private void Update()
    {
        Vector3 eulerAnglesToCamera = Quaternion.LookRotation((_camera.transform.position - transform.position).normalized).eulerAngles;
        Vector3 eulerAngles = transform.eulerAngles;

        if (_axesToAlign.x)
        {
            eulerAngles.x = eulerAnglesToCamera.x;
        }
        if (_axesToAlign.y)
        {
            eulerAngles.y = eulerAnglesToCamera.y;
        }
        if (_axesToAlign.z)
        {
            eulerAngles.z = eulerAnglesToCamera.z;
        }

        transform.eulerAngles = eulerAngles;
    }
}
