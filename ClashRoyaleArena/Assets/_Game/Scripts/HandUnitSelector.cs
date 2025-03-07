using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HandUnitSelector : MonoBehaviour
{
    [SerializeField] private Button _handUnit;
    [SerializeField] private RenderTexture _shadowContent;
    [SerializeField] private RawImage _shadowImage;
    [SerializeField] private GameObject _previewUnitMeshPrefab;
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private NavMeshSurface _navMeshSurface;
    [SerializeField] private InputActionReference _placeSelectionUnitInput;
    [SerializeField] private InputActionReference _cancelPlacementInput;
    [SerializeField] private TeamManager _playerTeam;
    [SerializeField] private Transform _unitsContainer;
    [SerializeField] private ParticleSystem _spawnParticles;

    private bool _isInPlacementMode;
    private bool _mouseIsOnArena;
    private Vector3 _mousePositionOnArena;
    private GameObject _previewUnitMesh;

    private void SetPlacementMode(bool isActive)
    {
        if (isActive == _isInPlacementMode)
        {
            return;
        }

        _isInPlacementMode = isActive;

        if (_isInPlacementMode)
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
        if (!_isInPlacementMode)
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

    private void RenderShadow()
    {
        if (!_isInPlacementMode || _mouseIsOnArena)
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
        if (!_isInPlacementMode)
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

    private void PlaceUnit()
    {
        if (!_isInPlacementMode || !_mouseIsOnArena)
        {
            return;
        }

        Unit unit = Instantiate(_unitPrefab, _previewUnitMesh.transform.position, _previewUnitMesh.transform.rotation, _unitsContainer);
        unit.Initialize(_playerTeam.EnemyTeam);
        Instantiate(_spawnParticles, unit.transform.position, Quaternion.identity);

        SetPlacementMode(false);
    }

    private void HandUnit_OnClicked()
    {
        SetPlacementMode(true);
    }

    private void PlaceSelectionUnitInput_Performed(InputAction.CallbackContext _)
    {
        PlaceUnit();
    }

    private void CancelPlacementInput_Performed(InputAction.CallbackContext _)
    {
        SetPlacementMode(false);
    }

    private void Awake()
    {
        _handUnit.onClick.AddListener(HandUnit_OnClicked);
        _placeSelectionUnitInput.action.performed += PlaceSelectionUnitInput_Performed;
        _cancelPlacementInput.action.performed += CancelPlacementInput_Performed;
    }

    private void Update()
    {
        CheckArenaCollisions();
        RenderShadow();
        RenderPreview();
    }
}
