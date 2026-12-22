/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ComponentPropertyPanel
 */

using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Controls the component property hologram panel, including its content,
/// visibility animations, camera-facing orientation, and VFX quality appearance.
/// </summary>
public class ComponentPropertyPanel : VFXLevelEventHandler
{
    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private GameObject _container;
    [SerializeField] private float _animDuration = 0.5f;
    private GameObject _mainCamera;
    public bool Visible {get; private set;} = false;

    private Label _title;

    private ComponentPropertyBlock[] _visualElement;
    private VisualElement _panel;
    private VisualElement _hologramEffect;

    private Coroutine _curCoroutine;
    private Coroutine _updateCoroutine;

    void Awake()
    {
        _panel = _uiDocument.rootVisualElement.Q<VisualElement>("Display");
        _hologramEffect = _uiDocument.rootVisualElement.Q<VisualElement>("HologramEffect");
        _panel.style.opacity = 0.0f;
        _panel.style.display = DisplayStyle.None;
        _title = _uiDocument.rootVisualElement.Q<Label>("Title");

        _visualElement = new ComponentPropertyBlock[4];

        for(int i = 0; i < 4; i++)
        {
            _visualElement[i]._block = _uiDocument.rootVisualElement.Q<VisualElement>("Property_" + (i+1));
            _visualElement[i]._label = _visualElement[i]._block.Q<Label>("Label");
            _visualElement[i]._value = _visualElement[i]._block.Q<Label>("Value");
            _visualElement[i]._block.style.display = DisplayStyle.None;
        }
        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
    }

    /// <summary>
    /// Populates the panel with component property data and sets its title.
    /// </summary>
    public void SetData(ComponentPropertyData[] componentPropertyDatas, string title)
    {
        if(_panel == null) return;
        _title.text = title;
        int id = 0;
        foreach(ComponentPropertyData data in componentPropertyDatas)
        {
            _visualElement[id]._block.style.display = DisplayStyle.Flex;
            _visualElement[id]._label.text = data.label;
            _visualElement[id]._value.text = data.value;
            id++;
        }
    }

    /// <summary>
    /// Toggles the panel's visibility, starting or stopping its orientation
    /// tracking and corresponding visibility animation.
    /// </summary>
    public void Interact()
    {
        Visible = !Visible;
        if(_curCoroutine != null) StopCoroutine(_curCoroutine);
        if(Visible)
        {
            _updateCoroutine = StartCoroutine(UpdatePanelOrientation());
            _curCoroutine = StartCoroutine(ShowPanelAnim());
        }
        else
        {
            if(_updateCoroutine != null) StopCoroutine(_updateCoroutine);
            _curCoroutine = StartCoroutine(HidePanelAnim());
        }
    }

    /// <summary>
    /// Resets the panel interaction, stopping active coroutines and hiding the panel.
    /// </summary>
    public void ResetInteraction()
    {
        Visible = false;
        if(_updateCoroutine != null) StopCoroutine(_updateCoroutine);
        if(_curCoroutine != null) StopCoroutine(_curCoroutine);

        _curCoroutine = StartCoroutine(HidePanelAnim());
    }
    private IEnumerator ShowPanelAnim()
    {
        _panel.style.display = DisplayStyle.Flex;
        float startOpacity = _panel.resolvedStyle.opacity;
        float elapsed = 0f;

        while (elapsed < _animDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _animDuration);

            _panel.style.opacity = Mathf.Lerp(startOpacity, 1.0f, t);

            yield return null;
        }
        _panel.style.opacity = 1.0f;
        _curCoroutine = null;
    }

    private IEnumerator HidePanelAnim()
    {
        float startOpacity = _panel.resolvedStyle.opacity;
        float elapsed = 0f;

        while (elapsed < _animDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _animDuration);

            _panel.style.opacity = Mathf.Lerp(startOpacity, 0.0f, t);

            yield return null;
        }
        _panel.style.opacity = 0.0f;
        _panel.style.display = DisplayStyle.None;
        _curCoroutine = null;
    }

    /// <summary>
    /// Continuously rotates the panel to face the camera while the camera
    /// remains within the permitted interaction distance. Resets the interaction
    /// when the camera moves outside that range.
    /// </summary>
    private IEnumerator UpdatePanelOrientation()
    {
        while (true)
        {
            Vector3 direction = _container.transform.position - _mainCamera.transform.position;
            if(direction.magnitude >= 3.5f) break;
            if(direction.magnitude < 1.0f) 
            {
                yield return null;
                continue;
            }
            direction.y = 0f;
            direction = direction.normalized;
            Quaternion local = Quaternion.LookRotation(direction);
            Vector3 forward = local * Vector3.forward;
            _container.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
            yield return null;
        }
        _updateCoroutine = null;
        ResetInteraction();
    }

    protected override void SetHighVFX()
    {
        _hologramEffect.style.display = DisplayStyle.Flex;
        SetPanelsAlpha(true, _panel);
    }

    protected override void SetLowVFX()
    {
        _hologramEffect.style.display = DisplayStyle.None;
        SetPanelsAlpha(false, _panel);
    }
}
