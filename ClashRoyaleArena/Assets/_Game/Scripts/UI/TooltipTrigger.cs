using Rascar.Toolbox.Serialization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
#if UNITY_LOCALIZATION_INSTALLED
using UnityEngine.Localization;
#endif

public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
#if UNITY_LOCALIZATION_INSTALLED
    [SerializeField] private LocalizedString _title;
    [SerializeField] private LocalizedString _subtitle;
    [SerializeField] private LocalizedString _content;
#else
    [SerializeField] private string _title;
    [SerializeField] private string _subtitle;
    [SerializeField] private string _content;
#endif


    [Tooltip("Overflow correction will be disabled if you override the default placement.")]
    [SerializeField] private Optional<UIPlacementAroundTargetInfo> _placementOverride;

    public TooltipInfo TooltipInfo { get; private set; }
    public UIPlacementAroundTargetInfo PlacementInfo => _placementOverride.Enabled ? _placementOverride.Value : TooltipManager.Instance.TooltipData.DefaultPlacement;
    public bool PlacementIsOverriden => _placementOverride.Enabled;
    public RectTransform TargetTransform { get; private set; }

    public UnityEvent<TooltipTrigger> OnDisabled { get; } = new();
    public UnityEvent<TooltipTrigger> OnUpdated { get; } = new();

#if UNITY_LOCALIZATION_INSTALLED
    public void SetContent(LocalizedString content, LocalizedString title = null, LocalizedString subtitle = null)
    {
        TooltipInfo = new TooltipInfo(content, title, subtitle);

        OnUpdated.Invoke(this);
    }
#endif

    public void SetContent(string content, string title = null, string subtitle = null)
    {
        TooltipInfo = new TooltipInfo(content, title, subtitle);

        OnUpdated.Invoke(this);
    }

    public void SetTarget()
    {
        TargetTransform = PlacementInfo.TargetOverride != null ? PlacementInfo.TargetOverride : GetComponent<RectTransform>();
    }

    private void Awake()
    {
        SetTarget();
        TooltipInfo = new(_content, _title, _subtitle);
    }

    private void OnDisable()
    {
        if (TooltipManager.HasInstance)
        {
            TooltipManager.Instance.RegisterTargetExited();
        }
    }

    public virtual void OnPointerEnter(PointerEventData data)
    {
        TooltipManager.Instance.RegisterTargetEntered(this);
    }

    public virtual void OnPointerExit(PointerEventData data)
    {
        TooltipManager.Instance.RegisterTargetExited();
    }
}
