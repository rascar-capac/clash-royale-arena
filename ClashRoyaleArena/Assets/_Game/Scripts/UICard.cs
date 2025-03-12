using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICard : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _summoningCost;
    [SerializeField] private Transform _visualsAnchor;
    [SerializeField] private TeamManager _playerTeam;
    [SerializeField] private CardsManager _cardsManager;

    public Unit Unit { get; private set; }
    public int Index { get; private set; }

    public void SetInteractable(bool isInteractable)
    {
        _button.interactable = isInteractable;

        if (isInteractable)
        {
            Unit.transform.SetParent(_visualsAnchor, false);
            Unit.transform.localPosition = -Unit.NavMeshAgent.height * 0.5f * Vector3.up;
        }
    }

    private void SetUnit(UnitData data)
    {
        if (data != null)
        {
            Unit = _playerTeam.CreateDummyUnit(data);
            SetInteractable(true);
            _summoningCost.text = data.SummoningCost.ToString();
        }
        else
        {
            Destroy(Unit.gameObject);
            SetInteractable(false);
            _summoningCost.text = string.Empty;
        }
    }

    private void Hand_OnCardAdded(UnitData data, int cardIndex)
    {
        if (cardIndex == Index)
        {
            SetUnit(data);
        }
    }

    private void Hand_OnCardRemoved(int cardIndex)
    {
        if (cardIndex == Index)
        {
            SetUnit(null);
        }
    }

    private void Button_OnClicked()
    {
        _cardsManager.CardPicker.PickCard(this);
    }

    private void Awake()
    {
        Index = transform.GetSiblingIndex();
        SetInteractable(false);

        _cardsManager.Hand.OnCardAdded.AddListener(Hand_OnCardAdded);
        _cardsManager.Hand.OnCardRemoved.AddListener(Hand_OnCardRemoved);

        _button.onClick.AddListener(Button_OnClicked);
    }
}
