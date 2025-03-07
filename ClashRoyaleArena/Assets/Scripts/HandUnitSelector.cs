using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class HandUnitSelector : MonoBehaviour
{
    [SerializeField] private Button _handUnit;
    [SerializeField] private RenderTexture _shadowContent;
    [SerializeField] private RawImage _shadowImage;
    [SerializeField] private GameObject _previewUnitMeshPrefab;
    [SerializeField] private NavMeshSurface _navMeshSurface;

    private bool _isInSelectMode;
    private bool _mouseIsOnArena;
    private Vector3 _mousePositionOnArena;
    private GameObject _previewUnitMesh;

    private void SetSelectMode(bool isActive)
    {
        _isInSelectMode = isActive;

        if (_isInSelectMode)
        {
            //use disabled unit prefab instead
            _previewUnitMesh = Instantiate(_previewUnitMeshPrefab);
            _previewUnitMesh.GetComponentInChildren<SkinnedMeshRenderer>().material.color = Color.yellow;
        }
        else
        {
            Destroy(_previewUnitMesh);
        }
    }

    private void CheckArenaCollisions()
    {
        if (!_isInSelectMode)
        {
            return;
        }

        _mouseIsOnArena = false;

        Plane plane = new(Vector3.up, _navMeshSurface.transform.position.y);
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);

            if (NavMesh.SamplePosition(hitPoint, out NavMeshHit hit, 5f, ~0))
            {
                _mouseIsOnArena = true;
                _mousePositionOnArena = hit.position;
            }
        }
    }

    private void HandleInputs()
    {
        //left click = place if hovering over arena and exit select mode
        //right click = exit select mode
    }

    private void RenderShadow()
    {
        if (!_isInSelectMode || _mouseIsOnArena)
        {
            _shadowImage.enabled = false;

            return;
        }

        _shadowImage.enabled = true;
        _shadowImage.texture = _shadowContent;
        _shadowImage.transform.position = Input.mousePosition;
    }

    private void RenderPreview()
    {
        if (!_isInSelectMode)
        {
            return;
        }

        if (!_mouseIsOnArena)
        {
            _previewUnitMesh.SetActive(false);

            return;
        }

        _previewUnitMesh.SetActive(true);
        _previewUnitMesh.transform.position = _mousePositionOnArena;
    }

    private void HandUnit_OnClicked()
    {
        //exit select mode if already active
        SetSelectMode(true);
    }

    private void Awake()
    {
        _handUnit.onClick.AddListener(HandUnit_OnClicked);
    }

    private void Update()
    {
        CheckArenaCollisions();
        HandleInputs();
        RenderShadow();
        RenderPreview();
    }
}
