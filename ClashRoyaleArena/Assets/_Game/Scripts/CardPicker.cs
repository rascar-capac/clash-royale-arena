using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class CardPicker : MonoBehaviour
{
    [SerializeField] private GameObject _previewPrefab;
    [SerializeField] private NavMeshSurface _navMeshSurface;
    [SerializeField] private InputActionReference _placeSelectionUnitInput;
    [SerializeField] private InputActionReference _cancelPlacementInput;
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private float _mouseLinkYPosition = 5f;
    [SerializeField] private float _mouseLinkOffset = 1f;

    private bool _mouseIsAboveArena;
    private Vector3 _mouseProjectionOnArena;
    private GameObject _preview;
    private UICard _pickedCard;

    public UnityEvent<Unit, int, Vector3> OnCardPlayed { get; } = new();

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
        if (_pickedCard == null || !_mouseIsAboveArena)
        {
            return;
        }

        Unit unit = _pickedCard.Unit;
        int index = _pickedCard.Index;
        Vector3 position = _preview.transform.position;

        SetPickedCard(null);
        OnCardPlayed.Invoke(unit, index, position);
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

    private void CheckIfMouseAboveArena()
    {
        if (_pickedCard == null)
        {
            return;
        }

        _mouseIsAboveArena = false;

        Vector3 unitProjection = _pickedCard.Unit.transform.position;
        unitProjection.y = _navMeshSurface.transform.position.y;

        if (NavMesh.SamplePosition(unitProjection, out NavMeshHit hit, 1f, ~0))
        {
            _mouseIsAboveArena = true;
            _mouseProjectionOnArena = hit.position;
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

        if (!_mouseIsAboveArena)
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
        CheckIfMouseAboveArena();
        MakeUnitFollowMouse();
        RenderPreview();
    }
}
