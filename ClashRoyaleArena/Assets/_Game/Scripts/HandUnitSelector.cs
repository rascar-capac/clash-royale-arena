using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class HandUnitSelector : MonoBehaviour
{
    [SerializeField] private HandUnit _handUnit;
    [SerializeField] private GameObject _previewPrefab;
    [SerializeField] private NavMeshSurface _navMeshSurface;
    [SerializeField] private InputActionReference _placeSelectionUnitInput;
    [SerializeField] private InputActionReference _cancelPlacementInput;
    [SerializeField] private Transform _unitsContainer;
    [SerializeField] private ParticleSystem _spawnParticles;
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private float _mouseLinkYPosition = 5f;
    [SerializeField] private float _mouseLinkOffset = 1f;

    private bool _isInPlacementMode;
    private bool _mouseIsAboveArena;
    private Vector3 _mouseProjectionOnArena;
    private GameObject _preview;
    private Unit _unit;

    private void SetPlacementMode(bool isActive)
    {
        if (isActive == _isInPlacementMode)
        {
            return;
        }

        _isInPlacementMode = isActive;

        if (_isInPlacementMode)
        {
            _preview = Instantiate(_previewPrefab);
        }
        else
        {
            Destroy(_preview);
        }
    }

    private void SetUnitAsLinked(bool isLinked, Unit unit = null)
    {
        if (isLinked)
        {
            _unit = unit;
            _unit.transform.SetParent(transform, false);
            _handUnit.gameObject.SetActive(false);
            SetPlacementMode(true);
        }
        else
        {
            _unit = null;
            RestoreHandUnit();
            SetPlacementMode(false);
        }
    }

    private void RestoreHandUnit()
    {
        if (!_isInPlacementMode)
        {
            return;
        }

        _handUnit.gameObject.SetActive(true);
    }

    private void CheckIfMouseAboveArena()
    {
        if (!_isInPlacementMode)
        {
            return;
        }

        _mouseIsAboveArena = false;

        Vector3 unitProjection = _unit.transform.position;
        unitProjection.y = _navMeshSurface.transform.position.y;

        if (NavMesh.SamplePosition(unitProjection, out NavMeshHit hit, 1f, ~0))
        {
            _mouseIsAboveArena = true;
            _mouseProjectionOnArena = hit.position;
        }
    }

    private void MakeUnitFollowMouse()
    {
        if (!_isInPlacementMode)
        {
            return;
        }

        Plane plane = new(Vector3.up, -_mouseLinkYPosition);
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);

            _unit.transform.position = hitPoint - Vector3.up * (_unit.NavMeshAgent.height + _mouseLinkOffset);
        }
    }

    private void RenderPreview()
    {
        if (!_isInPlacementMode)
        {
            return;
        }

        if (!_mouseIsAboveArena)
        {
            _preview.SetActive(false);

            return;
        }

        _preview.SetActive(true);
        _preview.transform.position = _mouseProjectionOnArena;
    }

    private void PlaceUnit()
    {
        if (!_isInPlacementMode || !_mouseIsAboveArena)
        {
            return;
        }

        _unit.transform.position = _preview.transform.position;
        _unit.transform.SetParent(_unitsContainer);
        _unit.SetAsDummy(false);

        Instantiate(_spawnParticles, _unit.transform.position, Quaternion.identity);

        SetPlacementMode(false);
    }

    private void HandUnit_OnUnitClicked(Unit unit)
    {
        SetUnitAsLinked(true, unit);
    }

    private void PlaceSelectionUnitInput_Performed(InputAction.CallbackContext _)
    {
        PlaceUnit();
    }

    private void CancelPlacementInput_Performed(InputAction.CallbackContext _)
    {
        SetUnitAsLinked(false);
    }

    private void Awake()
    {
        _handUnit.OnUnitClicked.AddListener(HandUnit_OnUnitClicked);
        _placeSelectionUnitInput.action.performed += PlaceSelectionUnitInput_Performed;
        _cancelPlacementInput.action.performed += CancelPlacementInput_Performed;
    }

    private void Update()
    {
        CheckIfMouseAboveArena();
        MakeUnitFollowMouse();
        RenderPreview();
    }
}
