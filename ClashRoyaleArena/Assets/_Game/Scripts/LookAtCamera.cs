using UnityEngine;

// make it more flexible
public class LookAtCamera : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    private void Awake()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
        }
    }

    private void Update()
    {
        Vector3 alignedCameraPosition = _camera.transform.position;
        alignedCameraPosition.x = transform.position.x;
        transform.LookAt(alignedCameraPosition);
    }
}
