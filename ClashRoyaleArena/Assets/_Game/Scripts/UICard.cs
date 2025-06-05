using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICard : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _summoningCost;
    [SerializeField] private Color _notSummonableColor;
    [SerializeField] private Transform _visualsAnchor;
    [SerializeField] private TeamManager _playerTeam;
    [SerializeField] private CardsManager _cardsManager;

    private Color _initialSummoningCostColor;
    private Unit _unit;
    private bool _unitIsInCard;

    public int Index { get; private set; }

    public Unit DetachUnit(Transform newContainer)
    {
        _unit.transform.SetParent(newContainer, false);
        _unitIsInCard = false;
        SetInteractable(false);

        return _unit;
    }

    public void PutUnitBack()
    {
        PlaceUnitAtCardVisualsAnchor();
        _unitIsInCard = true;
        CheckIfSummonable();
    }

    private void AssignUnitData(UnitData data)
    {
        if (data != null)
        {
            _unit = _playerTeam.CreateDummyUnit(data);
            PlaceUnitAtCardVisualsAnchor();
            _unitIsInCard = true;
            _summoningCost.text = data.SummoningCost.ToString();
            CheckIfSummonable();
        }
        else
        {
            Destroy(_unit.gameObject);
            _unitIsInCard = false;
            _summoningCost.text = string.Empty;
            SetInteractable(false);
        }
    }

    private void CheckIfSummonable()
    {
        if (!_unitIsInCard)
        {
            return;
        }

        bool is_playable = _cardsManager.SummoningPointsManager.HasEnough(_unit.Data.SummoningCost);
        SetInteractable(is_playable);
        _summoningCost.color = is_playable ? _initialSummoningCostColor : _notSummonableColor;
    }

    private void SetInteractable(bool isInteractable)
    {
        _button.interactable = isInteractable;
    }

    private void PlaceUnitAtCardVisualsAnchor()
    {
        _unit.transform.SetParent(_visualsAnchor, false);
        _unit.transform.localPosition = new Vector3(0f, -_unit.NavMeshAgent.height * 0.5f, -_unit.NavMeshAgent.radius);
    }

    private void Hand_OnCardAdded(UnitData data, int cardIndex)
    {
        if (cardIndex == Index)
        {
            AssignUnitData(data);
        }
    }

    private void Hand_OnCardRemoved(int cardIndex)
    {
        if (cardIndex == Index)
        {
            AssignUnitData(null);
        }
    }

    private void Button_OnClicked()
    {
        _cardsManager.CardPicker.PickCard(this);
    }

    private void SummoningPointsManager_OnPointsCountChanged(int newCount)
    {
        CheckIfSummonable();
    }

    private void Awake()
    {
        Index = transform.GetSiblingIndex();
        SetInteractable(false);

        _cardsManager.Hand.OnCardAdded.AddListener(Hand_OnCardAdded);
        _cardsManager.Hand.OnCardRemoved.AddListener(Hand_OnCardRemoved);

        _button.onClick.AddListener(Button_OnClicked);

        _initialSummoningCostColor = _summoningCost.color;
        _cardsManager.SummoningPointsManager.OnPointsCountChanged.AddListener(SummoningPointsManager_OnPointsCountChanged);
    }
}
