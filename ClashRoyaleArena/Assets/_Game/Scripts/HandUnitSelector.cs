using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HandUnitSelector : MonoBehaviour
{
    [SerializeField] private Button _handUnit;
    [SerializeField] private GameObject _previewPrefab;
    [SerializeField] private GameObject _shadowMeshPrefab;
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private UnitData _unitData;
    [SerializeField] private NavMeshSurface _navMeshSurface;
    [SerializeField] private InputActionReference _placeSelectionUnitInput;
    [SerializeField] private InputActionReference _cancelPlacementInput;
    [SerializeField] private TeamManager _playerTeam;
    [SerializeField] private Transform _unitsContainer;
    [SerializeField] private ParticleSystem _spawnParticles;
    [SerializeField] private float _shadowYPosition;
    [SerializeField] private Camera _mainCamera;

    private bool _isInPlacementMode;
    private bool _mouseIsAboveArena;
    private Vector3 _mouseProjectionOnArena;
    private GameObject _preview;
    private GameObject _shadow;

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
            _shadow = Instantiate(_shadowMeshPrefab);
            _preview = Instantiate(_previewPrefab);
        }
        else
        {
            Destroy(_shadow);
            Destroy(_preview);
        }
    }

    private void CheckIfMouseAboveArena()
    {
        if (!_isInPlacementMode)
        {
            return;
        }

        _mouseIsAboveArena = false;

        Vector3 shadowProjection = _shadow.transform.position;
        shadowProjection.y = _navMeshSurface.transform.position.y;

        if (NavMesh.SamplePosition(shadowProjection, out NavMeshHit hit, 1f, ~0))
        {
            _mouseIsAboveArena = true;
            _mouseProjectionOnArena = hit.position;
        }
    }

    private void RenderShadow()
    {
        if (!_isInPlacementMode)
        {
            return;
        }

        Plane plane = new(Vector3.up, -_shadowYPosition);
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);

            //make a shadow class with a ref to the unit to be able to fetch its size
            _shadow.transform.position = hitPoint - Vector3.up * 3f;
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

        Unit unit = Instantiate(_unitPrefab, _preview.transform.position, _preview.transform.rotation, _unitsContainer);
        unit.Initialize(_unitData, _playerTeam.EnemyTeam);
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
        CheckIfMouseAboveArena();
        RenderShadow();
        RenderPreview();
    }
}
