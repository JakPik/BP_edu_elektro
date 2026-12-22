/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: CameraControl
 */

using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles camera rotation based on player look input, with optional smoothing,
/// and provides camera positioning, direction, raycasting, and view reset functionality.
/// </summary>
public class CameraControl : MonoBehaviour
{
    [Header("Control Variables")]
    [SerializeField] private Transform orientation;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference c_lookAction;
    [SerializeField] private float _sensitivity = 0.01f;
    [SerializeField] private bool _smoothing = false;
    [SerializeField] private float _smoothness = 0.25f;

    [Header("Event Channels")]
    [SerializeField] private GenericEventChannel<ReloadEvent> reload;

    private Vector2 _lookDirection;
    private float _xRotation = 0f;
    private float _yRotation = 0f;

    private float _currentXRotation;
    private float _currentYRotation;

    private float _xVelocity;
    private float _yVelocity;

    /// <summary>
    /// Updates the camera orientation every frame based on the current look input.
    /// </summary>
    private void Update()
    {
        UpdateCameraLook();
    }

    private void UpdateCameraLook()
    {
        _lookDirection *= _sensitivity;
        
        _xRotation -= _lookDirection.y * (_smoothing? _smoothness : 1f);
        _yRotation += _lookDirection.x * (_smoothing? _smoothness : 1f);
        
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);


        if(_smoothing)
        {
            _currentXRotation = Mathf.SmoothDampAngle(
                _currentXRotation,
                _xRotation,
                ref _xVelocity,
                _smoothness
            );

            _currentYRotation = Mathf.SmoothDampAngle(
                _currentYRotation,
                _yRotation,
                ref _yVelocity,
                _smoothness
            );
        }
        else
        {
            _yRotation = _yRotation % 360f;
            _currentXRotation = _xRotation;
            _currentYRotation = _yRotation;
        }
        orientation.rotation = Quaternion.Euler(0, _currentYRotation, 0);
            transform.rotation = Quaternion.Euler(_currentXRotation, _currentYRotation, 0); 
    }

    /// <summary>
    /// Casts a ray from the camera forward to detect objects within the specified distance,
    /// ignoring trigger colliders and the configured excluded layers.
    /// </summary>
    /// <param name="distance">Maximum distance of the raycast.</param>
    /// <returns>A tuple containing whether an object was hit and the corresponding raycast hit information.</returns>
    public (bool, RaycastHit) CameraRayCast(float distance)
    {
        Ray ray = new Ray(transform.position, transform.forward);
        int excludedLayers = LayerMask.GetMask("Default", "Walls");
        LayerMask layerMask = ~excludedLayers;
        return (Physics.Raycast(ray, out RaycastHit hitInfo, distance, layerMask, QueryTriggerInteraction.Ignore), hitInfo);
    }

    /// <summary>
    /// Gets the camera's world position.
    /// </summary>
    /// <returns>The camera's current world position.</returns>
    public Vector3 GetCameraPosition() => transform.position;

    /// <summary>
    /// Gets the camera's forward direction.
    /// </summary>
    /// <returns>The camera's current forward direction.</returns>
    public Vector3 GetCameraForward() => transform.forward;

    /// <summary>
    /// Gets the transform used to represent the camera's horizontal orientation.
    /// </summary>
    /// <returns>The orientation transform.</returns>
    public Transform GetOrientation() => orientation;

    /// <summary>
    /// Resets the camera rotation to the specified rotation
    /// and synchronizes the internal rotation values.
    /// </summary>
    /// <param name="rotation">Rotation to apply to the camera.</param>
    public void ResetView(Quaternion rotation)
    {
        transform.rotation = rotation;
        _yRotation = transform.eulerAngles.y;
        _xRotation = 0f;
    }

    /// <summary>
    /// Initializes the camera's horizontal rotation using the specified caller's orientation.
    /// </summary>
    /// <param name="caller">Object whose horizontal rotation is used to initialize the camera view.</param>
    public void InitHandShake(GameObject caller)
    {
        _yRotation = caller.transform.eulerAngles.y;
    }

    /// <summary>
    /// Enables or disables camera rotation smoothing, typically for cinematic movement.
    /// </summary>
    /// <param name="cinematic"><see langword="true"/> to enable smoothing; otherwise, <see langword="false"/>.</param>
    public void ChangeCinematic(bool cinematic)
    {
        _smoothing = cinematic;
    }

    private void OnEnable()
    {
        lookAction.action.performed += OnLookInput;
        lookAction.action.canceled += OnLookInput;
        c_lookAction.action.performed += OnLookInput;
        c_lookAction.action.canceled += OnLookInput;
        reload.OnEventRaised += OnRoomReload;
    }

    private void OnDisable()
    {
        lookAction.action.performed -= OnLookInput;
        lookAction.action.canceled -= OnLookInput;
        c_lookAction.action.performed -= OnLookInput;
        c_lookAction.action.canceled -= OnLookInput;
        reload.OnEventRaised -= OnRoomReload;
    }

    private void OnRoomReload(ReloadEvent @event)
    {
        if(@event.LoadingState == LevelLoadingStates.LOADING_DATA_TRANSFER)
        {
            ResetView(@event.SpawnTransform.rotation);
        }
    }

    private void OnLookInput(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
        {
            _lookDirection = context.ReadValue<Vector2>();
        }
        else if (context.phase == InputActionPhase.Canceled)
        {
            _lookDirection = Vector2.zero;
        }
    }
}
