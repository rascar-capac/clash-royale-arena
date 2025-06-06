using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICard : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _notSummonableAlpha;
    [SerializeField] private TMP_Text _name;
    [SerializeField] private Image _summoningCostImage;
    [SerializeField] private Image _attackTypeImage;
    [SerializeField] private TooltipTrigger _attackTypeTooltip;
    [SerializeField] private string _meleeAttackText;
    [SerializeField] private string _rangeAttackText;
    [SerializeField] private Image _targetTypeImage;
    [SerializeField] private TooltipTrigger _targetTypeTooltip;
    [SerializeField] private string _targetAttackText;
    [SerializeField] private string _aoeAttackText;
    [SerializeField] private TMP_Text _summoningCost;
    [SerializeField] private Color _notSummonableColor;
    [SerializeField] private TMP_Text _damage;
    [SerializeField] private TMP_Text _distance;
    [SerializeField] private TMP_Text _radius;
    [SerializeField] private TMP_Text _duration;
    [SerializeField] private TMP_Text _speed;
    [SerializeField] private TMP_Text _unitCount;
    [SerializeField] private TMP_Text _health;
    [SerializeField] private Transform _visualsAnchor;
    [SerializeField] private TeamManager _playerTeam;
    [SerializeField] private CardsManager _cardsManager;
    [SerializeField] private Sprite _meleeAttackIcon;
    [SerializeField] private Sprite _rangeAttackIcon;
    [SerializeField] private Sprite _targetAttackIcon;
    [SerializeField] private Sprite _aoeAttackIcon;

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

            bool attackIsRange = data.AttackDistance > 5f;
            bool attackIsLastingAOE = data.ProjectilesLifetime > 0f;
            bool attackIsAOE = data.AttackIsAOE || data.ProjectilesAreAOE;

            _name.text = data.name;
            _summoningCost.text = data.SummoningCost.ToString();
            _attackTypeImage.sprite = attackIsRange ? _rangeAttackIcon : _meleeAttackIcon;
            _attackTypeTooltip.SetContent(attackIsRange ? _rangeAttackText : _meleeAttackText);
            _targetTypeImage.sprite = attackIsAOE ? _aoeAttackIcon : _targetAttackIcon;
            _targetTypeTooltip.SetContent(attackIsAOE ? _aoeAttackText : _targetAttackText);
            _damage.text = (data.ProjectilesDamagePerSecond > 0f ? data.ProjectilesDamagePerSecond : data.AttackDamagePerSecond).ToString("0.#");
            _distance.gameObject.SetActive(attackIsRange);
            _distance.text = data.AttackDistance.ToString("0.#");
            _radius.gameObject.SetActive(attackIsAOE);
            _radius.text = (attackIsRange ? data.ProjectilesDamageRadius : data.AttackDistance).ToString("0.#");
            _duration.gameObject.SetActive(attackIsLastingAOE);
            _duration.text = data.ProjectilesLifetime.ToString("0.#");
            _speed.text = data.MetersPerSecond.ToString("0.#");
            _unitCount.text = data.UnitCount.ToString();
            _health.text = data.HealthAmount.ToString();

            CheckIfSummonable();
        }
        else
        {
            Destroy(_unit.gameObject);
            _unitIsInCard = false;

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
        _canvasGroup.alpha = is_playable ? 1f : _notSummonableAlpha;
        _summoningCost.color = is_playable ? _initialSummoningCostColor : _notSummonableColor;
        _summoningCostImage.color = _summoningCost.color;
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
