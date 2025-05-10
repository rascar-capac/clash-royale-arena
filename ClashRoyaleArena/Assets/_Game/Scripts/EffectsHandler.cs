using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectsHandler : MonoBehaviour
{
    [SerializeField] private GameObject _lightningEffect;
    [SerializeField] private Instantiate _instantiate;
    [SerializeField] private Transform _container;

    private readonly Dictionary<EEffectType, EffectInfo> _effectMap = new();

    public void Add(EEffectType type, float duration)
    {
        if (_effectMap.ContainsKey(type))
        {
            EffectInfo info = _effectMap[type];
            info._endTime = Time.time + duration;
            _effectMap[type] = info;

            return;
        }

        GameObject visuals = type switch
        {
            EEffectType.Lightning => _instantiate
                                .SetPrefab(_lightningEffect)
                                .SetPositionAnchor(_container)
                                .SetContainer(_container)
                                .Trigger(),
            _ => null,
        };

        _effectMap.Add(type, new EffectInfo { _visuals = visuals, _endTime = Time.time + duration });
        StartCoroutine(RemoveEffectAfterDuration(type));
    }

    private IEnumerator RemoveEffectAfterDuration(EEffectType type)
    {
        while (Time.time < _effectMap[type]._endTime)
        {
            yield return null;
        }

        Destroy(_effectMap[type]._visuals);
        _effectMap.Remove(type);
    }

    private struct EffectInfo
    {
        public GameObject _visuals;
        public float _endTime;
    }
}

//make scriptable objects for each effect type with additional bonuses/maluses
public enum EEffectType
{
    Lightning = 1,
}