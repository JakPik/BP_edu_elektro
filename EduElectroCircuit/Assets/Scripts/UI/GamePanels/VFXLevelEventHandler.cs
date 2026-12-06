using UnityEngine;
using UnityEngine.UIElements;

public abstract class VFXLevelEventHandler: MonoBehaviour
{
    [SerializeField] protected GenericEventChannel<VFXLevelChange> _vfxLevelChangeChannel;
    private float _defaultPanelAlpha = 0f;
    private const float TransparencyOff = 1f;

    void OnEnable()
    {
        _vfxLevelChangeChannel.OnEventRaised += VFXLevelChanged;
        OnEnableCall();
    }

    void OnDisable()
    {
        _vfxLevelChangeChannel.OnEventRaised -= VFXLevelChanged;
        OnDisableCall();
    }

    private void VFXLevelChanged(VFXLevelChange @event)
    {
        switch(@event.vFXLevel)
        {
            case VFXLevel.HIGH_VFX:
                SetHighVFX();
            break;
            case VFXLevel.LOW_VFX:
                SetLowVFX();
            break;
        }
    }

    protected abstract void SetHighVFX();
    protected abstract void SetLowVFX();

    protected void SetPanelsAlpha(bool setDefault, VisualElement panel)
    {
        if(setDefault)
        {
            Color panelColor = panel.resolvedStyle.backgroundColor;
            if(_defaultPanelAlpha != 0f) panelColor.a = _defaultPanelAlpha;
            else _defaultPanelAlpha = panelColor.a;
            panel.style.backgroundColor = panelColor;
        }
        else
        {
            Color panelColor = panel.resolvedStyle.backgroundColor;
            _defaultPanelAlpha = panelColor.a;
            panelColor.a = TransparencyOff;
            panel.style.backgroundColor = panelColor;
        }
    }
    
    protected virtual void OnEnableCall() {}
    protected virtual void OnDisableCall() {}
}