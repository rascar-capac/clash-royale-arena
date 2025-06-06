using Cysharp.Threading.Tasks;
using Rascar.Toolbox;
using UnityEngine;

public class TooltipManager : Singleton<TooltipManager>
{
    [SerializeField] private TooltipData _tooltipData;

    private Tooltip _tooltip;
    private TooltipTrigger _currentTooltipTrigger;

    public TooltipData TooltipData => _tooltipData;

    public void RegisterTargetEntered(TooltipTrigger tooltipTrigger)
    {
        if (_currentTooltipTrigger != null)
        {
            _currentTooltipTrigger.OnDisabled.RemoveListener(TooltipTrigger_OnDisabled);
            _currentTooltipTrigger.OnUpdated.RemoveListener(TooltipTrigger_OnUpdated);
        }

        _currentTooltipTrigger = tooltipTrigger;
        _currentTooltipTrigger.OnUpdated.AddListener(TooltipTrigger_OnUpdated);

        if (!_currentTooltipTrigger.TooltipInfo.IsEmpty)
        {
            ShowTooltipAsync().Forget();
        }
    }

    public void RegisterTargetExited()
    {
        if (_currentTooltipTrigger == null)
        {
            return;
        }

        if (!_currentTooltipTrigger.TooltipInfo.IsEmpty)
        {
            _tooltip.Hide();
        }

        _currentTooltipTrigger.OnDisabled.RemoveListener(TooltipTrigger_OnDisabled);
        _currentTooltipTrigger.OnUpdated.RemoveListener(TooltipTrigger_OnUpdated);
        _currentTooltipTrigger = null;
    }

    public void RegisterTooltip(Tooltip tooltip)
    {
        if (_tooltip != null)
        {
            Destroy(_tooltip.gameObject);
        }

        _tooltip = tooltip;
        _tooltip.Hide();
    }

    private async UniTaskVoid ShowTooltipAsync()
    {
        _currentTooltipTrigger.OnDisabled.AddListener(TooltipTrigger_OnDisabled);

        await _tooltip.WaitAndShowAsync(_currentTooltipTrigger);
    }

    private void UpdateHoveredTooltip()
    {
        if (!_currentTooltipTrigger.TooltipInfo.IsEmpty)
        {
            ShowTooltipAsync().Forget();
        }
        else if (_tooltip.IsShown)
        {
            _tooltip.Hide();
        }
    }

    private void TooltipTrigger_OnDisabled(TooltipTrigger tooltip_trigger)
    {
        RegisterTargetExited();
    }

    private void TooltipTrigger_OnUpdated(TooltipTrigger tooltip_trigger)
    {
        if (tooltip_trigger != _currentTooltipTrigger)
        {
            return;
        }

        UpdateHoveredTooltip();
    }
}
