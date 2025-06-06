using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Threading;
using TMPro;
using UnityEngine;
#if UNITY_LOCALIZATION_INSTALLED
using UnityEngine.Localization;
#endif
using UnityEngine.UI;

[RequireComponent(typeof(LayoutElement), typeof(VerticalLayoutGroup), typeof(CanvasGroup))]
public class Tooltip : MonoBehaviour
{
#if UNITY_LOCALIZATION_INSTALLED
    [SerializeField] private TMPCustomTagsLocalizeStringEvent _titleLoc;
    [SerializeField] private TMPCustomTagsLocalizeStringEvent _subtitleLoc;
    [SerializeField] private TMPCustomTagsLocalizeStringEvent _contentLoc;
#endif
    [SerializeField] private TMP_Text _title = null;
    [SerializeField] private TMP_Text _subtitle = null;
    [SerializeField] private TMP_Text _content = null;
    [Header("Components")]
    [SerializeField] private RectTransform _rectTransform = null;
    [SerializeField] private LayoutElement _layoutElement = null;
    [SerializeField] private VerticalLayoutGroup _layoutGroup = null;
    [SerializeField] private CanvasGroup _canvasGroup = null;
    [SerializeField] private RectTransform _contextTransform = null;

    private Tween _fadeTween = null;
    private bool _delayIsCompleted = false;

    private CancellationTokenSource _cancellationTokenSource = null;

    public bool IsShown { get; private set; } = false;

    public void SetPosition(TooltipTrigger tooltipTrigger)
    {
        EOverflowCorrectionStrategy strategy = tooltipTrigger.PlacementIsOverriden ? EOverflowCorrectionStrategy.None : TooltipManager.Instance.TooltipData.OverflowCorrectionStrategy;
        _rectTransform.SetPlacementAroundTarget(tooltipTrigger.PlacementInfo, tooltipTrigger.TargetTransform, _contextTransform, strategy);
    }

    public async UniTask<Tween> WaitAndShowAsync(TooltipTrigger tooltipTrigger)
    {
        _cancellationTokenSource = new CancellationTokenSource();
        TooltipData tooltip_data = TooltipManager.Instance.TooltipData;

        try
        {
            _fadeTween?.Kill();

            IsShown = true;

            if (!gameObject.activeSelf
                || !_delayIsCompleted
                )
            {
                await UniTask.Delay((int)(tooltip_data.DelayBeforeDisplay * 1000), cancellationToken: _cancellationTokenSource.Token);
            }

            _fadeTween = await ShowAsync(tooltipTrigger, tooltip_data);
        }
        catch (OperationCanceledException) { }

        return _fadeTween;
    }

    private async UniTask<Tween> ShowAsync(TooltipTrigger tooltipTrigger, TooltipData tooltipData)
    {
        //:NOTE: this is necessary because sometimes the token gets cancelled and UniTask.Delay doesn't interrupt the execution in time.
        //The parameter cancelImmediately is supposed to solve this problem but it doesn't.
        //See https://github.com/Cysharp/UniTask?tab=readme-ov-file#cancellation-and-exception-handling
        if (!IsShown)
        {
            return null;
        }

        _delayIsCompleted = true;
        gameObject.SetActive(true);
        UpdateContent(tooltipTrigger.TooltipInfo);

        //:NOTE: this allows the placement to take in account the resizing induced by the content update,
        //and we have to wait until the end of the same update for it to be effective
        LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
        await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, _cancellationTokenSource.Token);

        //:NOTE: see note above
        if (!IsShown)
        {
            return null;
        }

        SetPosition(tooltipTrigger);

        Tween tween = _canvasGroup
            .DOFade(endValue: 1f, tooltipData.FadeDuration)
            .SetEase(tooltipData.FadeEase);

        return tween;
    }

    public Tween Hide()
    {
        TooltipData tooltipData = TooltipManager.Instance.TooltipData;

        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = null;
        _fadeTween?.Kill();

        IsShown = false;

        _fadeTween = _canvasGroup
            .DOFade(endValue: 0f, tooltipData.FadeDuration)
            .SetEase(tooltipData.FadeEase)
            .OnComplete(() =>
            {
                _delayIsCompleted = false;
                gameObject.SetActive(false);
            });

        return _fadeTween;
    }

    private void UpdateContent(TooltipInfo tooltipInfo)
    {
#if UNITY_LOCALIZATION_INSTALLED
        if (tooltip_info.IsLocalized)
        {
            UpdateLocalizedContent(tooltip_info.LocalizedContent, tooltip_info.LocalizedTitle, tooltip_info.LocalizedSubtitle);
        }
        else
        {
            UpdateTextContent(tooltip_info.Content, tooltip_info.Title, tooltip_info.Subtitle);
        }
#else
        UpdateTextContent(tooltipInfo.Content, tooltipInfo.Title, tooltipInfo.Subtitle);
#endif
    }

#if UNITY_LOCALIZATION_INSTALLED
    public void UpdateLocalizedContent(LocalizedString content, LocalizedString title, LocalizedString subtitle)
    {
        SetLocalizedTextsEnabled(true);

        bool hasTitle = !title.IsNullOrEmpty();
        bool hasSubtitle = !subtitle.IsNullOrEmpty();

        _titleLoc.StringReference = title;
        _title.gameObject.SetActive(hasTitle);

        _subtitleLoc.StringReference = subtitle;
        _subtitle.gameObject.SetActive(hasSubtitle);

        _contentLoc.StringReference = content;
    }
#endif

    public void UpdateTextContent(string content, string title, string subtitle)
    {
#if UNITY_LOCALIZATION_INSTALLED
        SetLocalizedTextsEnabled(false);
#endif

        bool hasTitle = !string.IsNullOrEmpty(title);
        bool hasSubtitle = !string.IsNullOrEmpty(subtitle);

        _title.text = title;
        _title.gameObject.SetActive(hasTitle);

        _subtitle.text = subtitle;
        _subtitle.gameObject.SetActive(hasSubtitle);

        _content.text = content;

        SelectTooltipFormat(hasTitle, hasSubtitle);
    }

    public void SelectTooltipFormat(bool hasTitle, bool hasSubtitle)
    {
        bool bigTooltip = hasTitle || hasSubtitle || _content.preferredWidth > _layoutElement.preferredWidth;

        _layoutElement.enabled = bigTooltip;
        _layoutGroup.childAlignment = bigTooltip ? TextAnchor.UpperLeft : TextAnchor.UpperCenter;
    }

#if UNITY_LOCALIZATION_INSTALLED
    private void SetLocalizedTextsEnabled(bool isEnabled)
    {
        _titleLoc.enabled = isEnabled;
        _subtitleLoc.enabled = isEnabled;
        _contentLoc.enabled = isEnabled;
    }

    private void Content_OnUpdateString(string content)
    {
        SelectTooltipFormat(_title.gameObject.activeSelf, _subtitle.gameObject.activeSelf);
    }
#endif

    private void Awake()
    {
        _canvasGroup.alpha = 0f;
        TooltipManager.Instance.RegisterTooltip(this);
    }

    private void Start()
    {
#if UNITY_LOCALIZATION_INSTALLED
        _contentLoc.OnUpdateString.AddListener(Content_OnUpdateString);
#endif
    }

    private void OnDestroy()
    {
        _cancellationTokenSource?.Cancel();
#if UNITY_LOCALIZATION_INSTALLED
        _contentLoc.OnUpdateString.RemoveListener(Content_OnUpdateString);
#endif
    }
}

public readonly struct TooltipInfo
{
    public string Title { get; }
    public string Subtitle { get; }
    public string Content { get; }
#if UNITY_LOCALIZATION_INSTALLED
    public LocalizedString LocalizedTitle { get; }
    public LocalizedString LocalizedSubtitle { get; }
    public LocalizedString LocalizedContent { get; }
    public readonly bool IsLocalized => !LocalizedContent.IsNullOrEmpty();
    public readonly bool IsEmpty => LocalizedContent.IsNullOrEmpty() && string.IsNullOrEmpty(Content);
#else
    public readonly bool IsEmpty => string.IsNullOrEmpty(Content);
#endif

    public TooltipInfo(string content, string title = null, string subtitle = null)
    {
        Title = title;
        Subtitle = subtitle;
        Content = content;
#if UNITY_LOCALIZATION_INSTALLED
        LocalizedTitle = null;
        LocalizedSubtitle = null;
        LocalizedContent = null;
#endif
    }

#if UNITY_LOCALIZATION_INSTALLED
    public TooltipInfo(LocalizedString content, LocalizedString title = null, LocalizedString subtitle = null)
    {
        LocalizedTitle = title;
        LocalizedSubtitle = subtitle;
        LocalizedContent = content;
        Title = null;
        Subtitle = null;
        Content = null;
    }
#endif
}
