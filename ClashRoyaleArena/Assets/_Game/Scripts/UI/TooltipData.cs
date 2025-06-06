using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(fileName = "TooltipData", menuName = "UI/TooltipData")]
public class TooltipData : ScriptableObject
{
    [SerializeField] private float _delayBeforeDisplay = 0.5f;
    [SerializeField] private float _fadeDuration = 0.5f;
    [SerializeField] private Ease _fadeEase = Ease.OutQuint;
    [Header("Default placement")]
    [SerializeField] private EPlacement _defaultPlacementType = EPlacement.BottomCenter;
    [Tooltip("Ignored if placement type is set to center.")]
    [SerializeField] private float _defaultPadding;
    [Space]
    [Tooltip("The mirroring strategy will fallback to the simple one if the placement type is set to center.")]
    [SerializeField] private EOverflowCorrectionStrategy _overflowCorrectionStrategy = EOverflowCorrectionStrategy.Mirroring;

    public float DelayBeforeDisplay => _delayBeforeDisplay;
    public float FadeDuration => _fadeDuration;
    public Ease FadeEase => _fadeEase;
    public EPlacement DefaultPlacementType => _defaultPlacementType;
    public float DefaultPadding => _defaultPadding;
    public EOverflowCorrectionStrategy OverflowCorrectionStrategy => _overflowCorrectionStrategy;
    public UIPlacementAroundTargetInfo DefaultPlacement => new(targetOverride: null, _defaultPlacementType, _defaultPadding, offset: Vector2.zero);
}

public enum EOverflowCorrectionStrategy
{
    None = 0,
    Simple = 1,
    Mirroring = 2
}
