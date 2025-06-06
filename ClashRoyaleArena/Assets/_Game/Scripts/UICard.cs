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
    [SerializeField] private TMP_Text _summoningCost;
    [SerializeField] private Color _notSummonableColor;
    [SerializeField] private TMP_Text _damage;
    [SerializeField] private Image _distanceImage;
    [SerializeField] private TMP_Text _distance;
    [SerializeField] private Image _attackTypeImage;
    [SerializeField] private Image _targetTypeImage;
    [SerializeField] private Image _attackSpeedImage;
    [SerializeField] private TMP_Text _speed;
    [SerializeField] private TMP_Text _unitCount;
    [SerializeField] private TMP_Text _health;
    [SerializeField] private Transform _visualsAnchor;
    [SerializeField] private TeamManager _playerTeam;
    [SerializeField] private CardsManager _cardsManager;
    [SerializeField] private Sprite _targetDistanceIcon;
    [SerializeField] private Sprite _aoeDistanceIcon;
    [SerializeField] private Sprite _meleeAttackIcon;
    [SerializeField] private Sprite _distanceAttackIcon;
    [SerializeField] private Sprite _targetAttackIcon;
    [SerializeField] private Sprite _aoeAttackIcon;
    [SerializeField] private Sprite _lastingAOEAttackIcon;
    [SerializeField] private Sprite[] _attackSpeedIcons;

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

            bool attackIsDistant = data.AttackDistance > 5f;
            bool attackIsLastingAOE = data.ProjectilesAreAOE && data.ProjectilesLifetime > 0f;

            _name.text = data.name;
            _summoningCost.text = data.SummoningCost.ToString();
            _damage.text = (attackIsDistant ? data.ProjectilesDamagePerSecond : data.AttackDamagePerSecond).ToString("0.#");
            _distance.gameObject.SetActive(attackIsDistant);
            _distanceImage.sprite = data.AttackIsAOE || data.ProjectilesAreAOE ? _aoeDistanceIcon : _targetDistanceIcon;
            _distance.text = data.AttackDistance.ToString();
            _attackTypeImage.sprite = attackIsDistant ? _distanceAttackIcon : _meleeAttackIcon;
            _targetTypeImage.sprite = data.AttackIsAOE || data.ProjectilesAreAOE ? _aoeAttackIcon : attackIsLastingAOE ? _lastingAOEAttackIcon : _targetAttackIcon;
            _attackSpeedImage.sprite = _attackSpeedIcons[data.AttackPeriod > 5f ? 0 : data.AttackPeriod > 2f ? 1 : 2];
            _speed.text = data.MetersPerSecond.ToString();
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
