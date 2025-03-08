using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HandUnit : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Transform _handVisualAnchor;
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private UnitData _data;
    [SerializeField] private TeamManager _playerTeam;

    private Unit _unit;

    public UnityEvent<Unit> OnUnitClicked { get; } = new();

    private void Button_OnClicked()
    {
        OnUnitClicked.Invoke(_unit);
    }

    private void Awake()
    {
        _unit = Instantiate(_unitPrefab);
        _unit.Initialize(_data, _playerTeam.EnemyTeam);

        _button.onClick.AddListener(Button_OnClicked);
    }

    private void OnEnable()
    {
        _unit.transform.SetParent(_handVisualAnchor, false);
        _unit.transform.localPosition = -_unit.NavMeshAgent.height * 0.5f * Vector3.up;
        _unit.SetAsDummy(true);
    }
}
