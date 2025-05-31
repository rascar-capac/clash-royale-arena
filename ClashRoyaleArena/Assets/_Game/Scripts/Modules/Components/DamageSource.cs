using System.Collections.Generic;
using System.Linq;
using Rascar.Toolbox.Collections;
using UnityEngine;
using UnityEngine.Events;

// TODO: divide in multiple components for each way of inflicting damage
public class DamageSource : MonoBehaviour
{
    [SerializeField] private float _damageAmount = 1f;
    [SerializeField] private List<Health> _damageableTargets;
    [SerializeField] private List<string> _damageableTags;
    [SerializeField] private LayerMask _damageableLayers;
    [Space]
    [Tooltip("Enable to deal proximity damage from the start to objects in the specified radius with the specified period.")]
    [SerializeField] private bool _startsOnAwake;
    [Tooltip("Put 0 here to only deal proximity damage once, when triggered.")]
    [SerializeField] private float _damagePeriod;
    [SerializeField] private float _damageRadius;
    [SerializeField] private SerializableDictionary<EEffectType, float> _effectToDurationMap;

    [SerializeField] private UnityEvent _onDamageDealt = new();

    private bool _proximityDamageIsActive;
    private readonly Dictionary<Health, float> _damageTimerMap = new();
    private Dictionary<Health, float> _proximityDamageTimerMap = new();
    private bool _damageWasAlreadyDealtOnce;
    private TeamManager _teamToAvoid;

    public UnityEvent OnDamageDealt => _onDamageDealt;

    public void Initialize(float damageAmount, float damagePeriod,
        float damageRadius, TeamManager teamToAvoid, SerializableDictionary<EEffectType, float> effectToDurationMap)
    {
        _damageAmount = damageAmount;
        _damagePeriod = damagePeriod;
        _damageRadius = damageRadius;
        _teamToAvoid = teamToAvoid;
        _effectToDurationMap = effectToDurationMap;
    }

    public bool TryDealDamageInstant(Health target)
    {
        if (target == null)
        {
            DealDamageInArea();

            return true;
        }

        if (GameObjectHasDamageableHealth(target))
        {
            DealDamage(target);

            return true;
        }

        return false;
    }

    public void TryDealDamageInstant()
    {
        TryDealDamageInstant(null);
    }

    public bool TryStartDealingDamage(Health target)
    {
        if (gameObject == null)
        {
            _proximityDamageIsActive = true;

            return true;
        }

        if (GameObjectHasDamageableHealth(target))
        {
            if (_damagePeriod == 0f)
            {
                DealDamage(target);
            }
            else
            {
                _damageTimerMap.Add(target, 0f);
            }

            return true;
        }

        return false;
    }

    public void TryStartDealingDamage()
    {
        TryStartDealingDamage(null);
    }

    public bool TryStopDealingDamage(Health target = null)
    {
        if (target == null)
        {
            _proximityDamageIsActive = false;

            return true;
        }

        if (GameObjectHasDamageableHealth(target))
        {
            _damageTimerMap.Remove(target);

            return true;
        }

        return false;
    }

    public void SetDamageableTargets(List<Health> targets)
    {
        _damageableTargets.Clear();
        _damageableTargets.AddRange(targets);
    }

    public void SetDamageableTarget(Health target)
    {
        _damageableTargets.Clear();
        _damageableTargets.Add(target);
    }

    public void AddDamageableTarget(Health target)
    {
        _damageableTargets.Add(target);
    }

    private bool GameObjectHasDamageableHealth(Health target)
    {
        // TODO: use scriptable objects to have a modular system for conditions
        return (_damageableTargets.Count == 0 || _damageableTargets.Contains(target)) && (_damageableTags.Count == 0 || _damageableTags.Contains(target.tag)) && target.OwningTeam != _teamToAvoid;
    }

    private void DealDamage(Health health)
    {
        if (_damageAmount > 0f)
        {
            health.Hurt(_damageAmount);
        }
        else
        {
            health.Heal(-_damageAmount);
        }

        foreach ((EEffectType effectType, float duration) in _effectToDurationMap)
        {
            health.AddEffect(effectType, duration);
        }

        _onDamageDealt.Invoke();
    }

    private void DealDamageInArea()
    {
        Collider[] colliders = new Collider[100];
        Physics.OverlapSphereNonAlloc(transform.position, _damageRadius, colliders, _damageableLayers, QueryTriggerInteraction.Collide);

        foreach (Collider collider in colliders)
        {
            if (collider == null)
            {
                continue;
            }

            if (collider.TryGetComponent(out Health target) && !GameObjectHasDamageableHealth(target))
            {
                continue;
            }

            DealDamage(target);
        }
    }

    private void DealDamageOverTime()
    {
        List<Health> targets = _damageTimerMap.Keys.ToList();

        foreach (Health target in targets)
        {
            _damageTimerMap[target] -= Time.deltaTime;

            // we use a while to compensate potentially skipped spawns due to frame drops
            while (_damageTimerMap[target] < 0f)
            {
                DealDamage(target);
                _damageTimerMap[target] += _damagePeriod;
            }
        }
    }

    private void CheckProximityDamage()
    {
        if (!_proximityDamageIsActive)
        {
            return;
        }

        if (_damagePeriod == 0f && _damageWasAlreadyDealtOnce)
        {
            return;
        }

        Collider[] colliders = new Collider[100];
        Physics.OverlapSphereNonAlloc(transform.position, _damageRadius, colliders, _damageableLayers, QueryTriggerInteraction.Collide);

        //LINQ request that returns the intersection between the current map and the colliders array,
        //so only the elements whose key is also in the colliders
        _proximityDamageTimerMap = _proximityDamageTimerMap
            .Where(time => time.Key != null && colliders.Any(collider => collider != null && collider.gameObject == time.Key.gameObject))
            .ToDictionary(time => time.Key, time => time.Value);

        foreach (Collider collider in colliders)
        {
            if (collider == null)
            {
                continue;
            }

            if (collider.TryGetComponent(out Health target) && !GameObjectHasDamageableHealth(target))
            {
                continue;
            }

            if (!_proximityDamageTimerMap.ContainsKey(target))
            {
                _proximityDamageTimerMap.Add(target, 0f);
            }

            _proximityDamageTimerMap[target] -= Time.deltaTime;

            if (_damagePeriod == 0f)
            {
                DealDamage(target);
            }
            else
            {
                while (_proximityDamageTimerMap[target] < 0f)
                {
                    DealDamage(target);
                    _proximityDamageTimerMap[target] += _damagePeriod;
                }
            }
        }

        _damageWasAlreadyDealtOnce = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, _damageRadius);
    }

    private void Awake()
    {
        if (_startsOnAwake)
        {
            _proximityDamageIsActive = true;
        }
    }

    private void Update()
    {
        DealDamageOverTime();
        CheckProximityDamage();
    }
}
