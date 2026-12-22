/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: VFXLevelEventHandler
 */

using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Base class for handling visual effects changes based on the configured VFX quality level.
/// Provides lifecycle hooks and utilities for controlling UI panel transparency.
/// </summary>
public abstract class VFXLevelEventHandler: MonoBehaviour
{
    [SerializeField] protected GenericVoidEventChannel _vfxLevelChangeChannel;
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

    private void VFXLevelChanged()
    {
        switch(PersistanceManager.GetVFXLevel())
        {
            case VFXLevel.HIGH_VFX:
                SetHighVFX();
            break;
            case VFXLevel.LOW_VFX:
                SetLowVFX();
            break;
        }
    }

    /// <summary>
    /// Defines the visual changes to apply when high-quality VFX are enabled.
    /// </summary>
    protected abstract void SetHighVFX();

    /// <summary>
    /// Defines the visual changes to apply when low-quality VFX are enabled.
    /// </summary>
    protected abstract void SetLowVFX();

    /// <summary>
    /// Sets the alpha value of the specified panels.
    /// </summary>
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
    
    /// <summary>
    /// Optional initialization hook for derived classes. Override this method
    /// instead of declaring a separate Unity <c>OnEnable</c> callback.
    /// </summary>
    protected virtual void OnEnableCall() {}

    /// <summary>
    /// Optional cleanup hook for derived classes. Override this method
    /// instead of declaring a separate Unity <c>OnDisable</c> callback.
    /// </summary>
    protected virtual void OnDisableCall() {}
}