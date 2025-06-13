using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [Tooltip("If empty, float values below will be used.")]
    [SerializeField] private FloatInRange _healthAsset;
    [SerializeField] private float _initialHealth;
    [SerializeField] private float _minHealth;
    [SerializeField] private float _maxHealth;
    [SerializeField] private EffectsHandler _effectsHandler;
    [SerializeField] private Collider _collider;

    [SerializeField] private UnityEvent<float> _onInitialized = new();
    [SerializeField] private UnityEvent<float> _onHurt = new();
    [SerializeField] private UnityEvent<float> _onHealed = new();
    [SerializeField] private UnityEvent _onMinReached = new();

    private float _health;
    private TeamManager _owningTeam;
    private int _attackersCount;

    public bool IsAtMin => _healthAsset != null ? _healthAsset.Value == _healthAsset.MinValue : _health == _minHealth;
    public Collider Collider => _collider;
    public TeamManager OwningTeam => _owningTeam;
    public int AttackersCount { get => _attackersCount; set => _attackersCount = value; }

    public UnityEvent<float> OnInitialized => _onInitialized;
    public UnityEvent<float> OnHurt => _onHurt;
    public UnityEvent<float> OnHealed => _onHealed;
    public UnityEvent OnMinReached => _onMinReached;

    public void Initialize(TeamManager owningTeam, float maxHealth, float minHealth = 0f, float initialHealth = -1)
    {
        _owningTeam = owningTeam;
        _maxHealth = maxHealth;
        _minHealth = minHealth;
        _initialHealth = initialHealth == -1 ? maxHealth : initialHealth;
        _health = _initialHealth;

        _onInitialized.Invoke(GetRatio());
    }

    public void Hurt(float damagePercentage)
    {
        ModifyHealth(-damagePercentage);
        _onHurt.Invoke(GetRatio());
    }

    public void Heal(float healPercentage)
    {
        ModifyHealth(healPercentage);
        _onHealed.Invoke(GetRatio());
    }

    public void AddEffect(EEffectType type, float duration)
    {
        if (!IsAtMin)
        {
            _effectsHandler.Add(type, duration);
        }
    }

    private void ModifyHealth(float healthToAdd)
    {
        if (_healthAsset != null)
        {
            _healthAsset.Value += healthToAdd;
        }
        else
        {
            _health = Mathf.Clamp(_health + healthToAdd, _minHealth, _maxHealth);
        }

        if (IsAtMin)
        {
            _onMinReached.Invoke();
        }
    }

    private float GetRatio()
    {
        return _healthAsset != null ? _healthAsset.CurrentRatio : Mathf.InverseLerp(_minHealth, _maxHealth, _health);
    }

    private void Awake()
    {
        _health = _initialHealth;

        if (_initialHealth != 0 || _minHealth != 0 || _maxHealth != 0)
        {
            OnInitialized.Invoke(GetRatio());
        }
    }
}
