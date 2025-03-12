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

    public UnityEvent<UnitData, int, Vector3> OnCardPlayed { get; } = new();

    public void PickCard(UICard pickedCard)
    {
        if (_pickedCard != null)
        {
            _pickedCard.SetInteractable(true);
        }

        SetPickedCard(pickedCard);
    }

    private void PlayCard()
    {
        if (_pickedCard == null || !_mouseIsAboveSpawnZone)
        {
            return;
        }

        UnitData data = _pickedCard.Unit.Data;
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
            _pickedCard.SetInteractable(false);
            _pickedCard.Unit.transform.SetParent(transform, false);
            _preview = Instantiate(_previewPrefab);
        }
        else
        {
            previousCard.SetInteractable(true);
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

        if (_playerTeam.TryGetClosestSpawnPosition(_pickedCard.Unit.transform.position, out Vector3 navMeshPosition))
        {
            _mouseIsAboveSpawnZone = true;
            _mouseProjectionOnArena = navMeshPosition;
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

            _pickedCard.Unit.transform.position = hitPoint - Vector3.up * (_pickedCard.Unit.NavMeshAgent.height + _mouseLinkOffset);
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
