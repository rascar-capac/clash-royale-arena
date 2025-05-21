using System.Collections.Generic;
using System.Linq;
using Rascar.Toolbox.Collections;
using UnityEngine;
using UnityEngine.Events;

// TODO: divide in multiple components for each way of inflicting damage
public class DamageSource : MonoBehaviour
{
    [SerializeField] private float _damageAmount = 1f;
    [SerializeField] private List<GameObject> _damageableTargets;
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

    public LayerMask DamageableLayers { get => _damageableLayers; set => _damageableLayers = value; }
    public float DamageAmount { get => _damageAmount; set => _damageAmount = value; }
    public float DamagePeriod { get => _damagePeriod; set => _damagePeriod = value; }
    public float DamageRadius { get => _damageRadius; set => _damageRadius = value; }
    public TeamManager TeamToAvoid { get; set; }
    public SerializableDictionary<EEffectType, float> EffectToDurationMap { get => _effectToDurationMap; set => _effectToDurationMap = value; }

    public UnityEvent OnDamageDealt => _onDamageDealt;

    public bool TryDealDamageInstant(GameObject gameObject)
    {
        if (gameObject == null)
        {
            DealDamageInArea();

            return true;
        }

        if (GameObjectHasDamageableHealth(gameObject, out Health health))
        {
            DealDamage(health);

            return true;
        }

        return false;
    }

    public void TryDealDamageInstant()
    {
        TryDealDamageInstant(null);
    }

    public bool TryStartDealingDamage(GameObject gameObject)
    {
        if (gameObject == null)
        {
            _proximityDamageIsActive = true;

            return true;
        }

        if (GameObjectHasDamageableHealth(gameObject, out Health health))
        {
            if (_damagePeriod == 0f)
            {
                DealDamage(health);
            }
            else
            {
                _damageTimerMap.Add(health, 0f);
            }

            return true;
        }

        return false;
    }

    public void TryStartDealingDamage()
    {
        TryStartDealingDamage(null);
    }

    public bool TryStopDealingDamage(GameObject gameObject = null)
    {
        if (gameObject == null)
        {
            _proximityDamageIsActive = false;

            return true;
        }

        if (GameObjectHasDamageableHealth(gameObject, out Health health))
        {
            _damageTimerMap.Remove(health);

            return true;
        }

        return false;
    }

    public void SetDamageableTargets(List<GameObject> targets)
    {
        _damageableTargets.Clear();
        _damageableTargets.AddRange(targets);
    }

    public void SetDamageableTarget(GameObject target)
    {
        _damageableTargets.Clear();
        _damageableTargets.Add(target);
    }

    public void AddDamageableTarget(GameObject target)
    {
        _damageableTargets.Add(target);
    }

    private bool GameObjectHasDamageableHealth(GameObject gameObject, out Health health)
    {
        health = null;

        // TODO: use scriptable objects to have a modular system for conditions
        return (_damageableTargets.Count == 0 || _damageableTargets.Contains(gameObject)) && (_damageableTags.Count == 0 || _damageableTags.Contains(gameObject.tag)) && gameObject.TryGetComponent(out health) && (!gameObject.TryGetComponent(out Unit unit) || unit.OwningTeam != TeamToAvoid);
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

            if (!GameObjectHasDamageableHealth(collider.gameObject, out Health health))
            {
                continue;
            }

            DealDamage(health);
        }
    }

    private void DealDamageOverTime()
    {
        List<Health> targets = _damageTimerMap.Keys.ToList();

        foreach (Health health in targets)
        {
            _damageTimerMap[health] -= Time.deltaTime;

            // we use a while to compensate potentially skipped spawns due to frame drops
            while (_damageTimerMap[health] < 0f)
            {
                DealDamage(health);
                _damageTimerMap[health] += _damagePeriod;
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

            if (!GameObjectHasDamageableHealth(collider.gameObject, out Health health))
            {
                continue;
            }

            if (!_proximityDamageTimerMap.ContainsKey(health))
            {
                _proximityDamageTimerMap.Add(health, 0f);
            }

            _proximityDamageTimerMap[health] -= Time.deltaTime;

            if (_damagePeriod == 0f)
            {
                DealDamage(health);
            }
            else
            {
                while (_proximityDamageTimerMap[health] < 0f)
                {
                    DealDamage(health);
                    _proximityDamageTimerMap[health] += _damagePeriod;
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
