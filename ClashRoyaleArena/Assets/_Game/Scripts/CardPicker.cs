using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class CardPicker : MonoBehaviour
{
    [SerializeField] private GameObject _previewPrefab;
    [SerializeField] private InputActionReference _placeSelectionUnitInput;
    [SerializeField] private InputActionReference _cancelPlacementInput;
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private float _mouseLinkYPosition = 5f;
    [SerializeField] private float _mouseLinkOffset = 1f;
    [SerializeField] private TeamManager _playerTeam;

    private bool _mouseIsAboveSpawnZone;
    private Vector3 _mouseProjectionOnArena;
    private GameObject _preview;
    private UICard _pickedCard;
    private Unit _pickedUnit;

    public UnityEvent<UnitData, int, Vector3> OnCardPlayed { get; } = new();

    public void PickCard(UICard pickedCard)
    {
        if (_pickedCard != null)
        {
            _pickedCard.PutUnitBack();
        }

        SetPickedCard(pickedCard);
    }

    private void PlayCard()
    {
        if (_pickedCard == null || !_mouseIsAboveSpawnZone)
        {
            return;
        }

        UnitData data = _pickedUnit.Data;
        int index = _pickedCard.Index;
        Vector3 position = _preview.transform.position;

        SetPickedCard(null);
        OnCardPlayed.Invoke(data, index, position);
    }

    private void CancelPicking()
    {
        if (_pickedCard == null)
        {
            return;
        }

        SetPickedCard(null);
    }

    private void SetPickedCard(UICard pickedCard)
    {
        if (pickedCard == _pickedCard)
        {
            return;
        }

        UICard previousCard = _pickedCard;
        _pickedCard = pickedCard;

        if (_pickedCard != null)
        {
            _pickedUnit = _pickedCard.DetachUnit(newContainer: transform);
            _preview = Instantiate(_previewPrefab);
            _preview.transform.localScale = new Vector3(_pickedUnit.Data.SpawnSpreadRadius, 1f, _pickedUnit.Data.SpawnSpreadRadius);
        }
        else
        {
            previousCard.PutUnitBack();
            _pickedUnit = null;
            Destroy(_preview);
        }
    }

    private void CheckIfMouseAboveSpawnZone()
    {
        if (_pickedCard == null)
        {
            return;
        }

        _mouseIsAboveSpawnZone = false;

        if (_playerTeam.TryGetProjectedPositionInSpawnArea(_pickedUnit.transform.position, out Vector3 projectedPosition))
        {
            _mouseIsAboveSpawnZone = true;
            _mouseProjectionOnArena = projectedPosition;
        }
    }

    private void MakeUnitFollowMouse()
    {
        if (_pickedCard == null)
        {
            return;
        }

        Plane plane = new(Vector3.up, -_mouseLinkYPosition);
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);

            _pickedUnit.transform.position = hitPoint - Vector3.up * (_pickedUnit.NavMeshAgent.height + _mouseLinkOffset);
        }
    }

    private void RenderPreview()
    {
        if (_pickedCard == null)
        {
            return;
        }

        if (!_mouseIsAboveSpawnZone)
        {
            _preview.SetActive(false);

            return;
        }

        _preview.SetActive(true);
        _preview.transform.position = _mouseProjectionOnArena;
    }

    private void PlaceSelectionUnitInput_Performed(InputAction.CallbackContext _)
    {
        PlayCard();
    }

    private void CancelPlacementInput_Performed(InputAction.CallbackContext _)
    {
        CancelPicking();
    }

    private void Awake()
    {
        _placeSelectionUnitInput.action.performed += PlaceSelectionUnitInput_Performed;
        _cancelPlacementInput.action.performed += CancelPlacementInput_Performed;
    }

    private void Update()
    {
        CheckIfMouseAboveSpawnZone();
        MakeUnitFollowMouse();
        RenderPreview();
    }
}
