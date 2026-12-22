/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: PlayerInteractionControl
 */

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player interactions with objects, including interaction detection,
/// grabbing, holding, moving, and dropping objects. Updates the interaction UI
/// and responds to player input and room reload events.
/// </summary>
public class PlayerInteractionControl : MonoBehaviour
{
    [SerializeField] private CameraControl cameraControl;
    [SerializeField] private Transform orientation;
    [Header("Hold/Grab params")]
    [SerializeField] private float followSpeed = 10f;
    [SerializeField] private float _reloadHoldDuration = 3f;

    [SerializeField] private float smoothness = 15f;
    [SerializeField] private float dropDistance = 1f;
    [SerializeField] private float holdDistance = 2.0f;
    [Space(10)]
    [SerializeField] private bool holding = false;
    [SerializeField] private GrabbedObject grabbedObject = new GrabbedObject();
    [Space(10)]
    [SerializeField] private IInteractable interactable;

    [Space(10)]
    [Header("Player actions")]
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private InputActionReference holdtAction;
    [SerializeField] private InputActionReference _respawnAction;

    [Header("Raised Events")]
    [SerializeField] private GenericEventChannel<ReloadRequestEvent> reloadRequest;
    [Header("Event Channels")]
    [SerializeField] private GenericEventChannel<ReloadEvent> reload;

    private InteractionControlData _interactData = new InteractionControlData
    {
        show = false,
        label = "Interact"
    };
    private InteractionControlData _grabData = new InteractionControlData
    {
        show = false,
        label = ""
    };

    private InteractionControlData _reloadData = new InteractionControlData
    {
        show = false,
        label = ""
    };

    private Coroutine _realoadHoldCoroutine;
    private float _reloadProgress;
    private bool _lockReload;

    /// <summary>
    /// Updates the object detected by the camera raycast and refreshes
    /// the interaction and grabbing information displayed in the UI.
    /// </summary>
    private void Update()
    {
        RayCast();
        _interactData.show = interactable == null? false: interactable.CanInteract();
        _interactData.label = interactable?.GetInteractionLabel();
        _grabData.label = grabbedObject.grabable?.GetGrabbableLable();
        if(holding)
        {
            _interactData.show = false;
        }
        else
        {
            _grabData.show = grabbedObject.grabable == null? false : grabbedObject.grabable.CanGrab();
        }
        GameUIControl.Instance.UpdateInteraction(
            _interactData,
            _grabData,
            _reloadData,
            _reloadProgress);
    }

    /// <summary>
    /// Updates the position and rotation of the currently held object
    /// and drops it if it moves beyond the allowed distance from the player.
    /// </summary>
    private void FixedUpdate()
    {
        UpdateHold();
    }

    /// <summary>
    /// Moves and rotates the held object towards the target holding position.
    /// Drops the object if it exceeds the maximum allowed distance from the player.
    /// </summary>
    private void UpdateHold()
    {
        if (!holding || grabbedObject.component == null) return;

        Vector3 newPos = cameraControl.GetCameraForward() * holdDistance + cameraControl.GetCameraPosition();
        Vector3 direction = newPos - grabbedObject.component.transform.position;
        Vector3 targetVelocity = direction * followSpeed;
        Vector3 maxHoldDistance = transform.position - grabbedObject.component.transform.position;

        if (Math.Abs(maxHoldDistance.magnitude) > dropDistance)
        {
            Drop();
            return;
        }

        grabbedObject.object_rb.linearVelocity = Vector3.Lerp(
            grabbedObject.object_rb.linearVelocity,
            targetVelocity,
            smoothness * Time.fixedDeltaTime
        );
        Quaternion targetRotation = orientation.rotation * Quaternion.Euler(0f, 90f, 0f);
        grabbedObject.object_rb.MoveRotation(
            Quaternion.RotateTowards(
                grabbedObject.object_rb.rotation,
                targetRotation,
                smoothness
            )
        );
    }

    /// <summary>
    /// Detects interactable and grabbable objects in the camera's view
    /// and updates their interaction information.
    /// </summary>
    private void RayCast()
    {
        var (found, hitInfo) = cameraControl.CameraRayCast(holdDistance * 1.5f);
        if (!found /*|| hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Walls")*/)
        {
            if (!holding) grabbedObject.Refresh();

            interactable?.DisplayInfo(false);
            interactable = null;
            return;
        }

        GameObject obj = hitInfo.collider.gameObject;
        if (obj.TryGetComponent(out IInteractable interact))
        {
            HandleInteractable(interact, hitInfo);
        }
        if (!holding && obj != grabbedObject.component && obj.TryGetComponent(out IGrabbable grabable))
        {
            HandleGrabbable(grabable, hitInfo, obj);
        }
    }

    private void HandleInteractable(IInteractable interact, RaycastHit hitInfo)
    {
        if(interact != interactable)
            {
                interactable?.DisplayInfo(false);
                interactable = interact;
            }
            interactable.DisplayInfo(true, hitInfo);
    }

    private void HandleGrabbable(IGrabbable grabable, RaycastHit hitInfo, GameObject obj)
    {
        grabbedObject.component = hitInfo.collider.gameObject;
        grabbedObject.grabable = grabable;
        grabbedObject.object_rb = hitInfo.collider.gameObject.GetComponent<Rigidbody>();
        if(obj.TryGetComponent(out CircuitComponent component))
        {
            grabbedObject.circuitComponent = component;
        }
        if (grabbedObject.object_rb == null)
        {
            grabbedObject.Refresh();
        }
    }

    private void OnEnable()
    {
        interactAction.action.started += OnInteract;
        holdtAction.action.started += OnHold;
        reload.OnEventRaised += OnRoomReload;
        _respawnAction.action.performed += OnRespawn;
        _respawnAction.action.canceled += OnRespawn;
    }

    private void OnDisable()
    {
        interactAction.action.started -= OnInteract;
        holdtAction.action.started -= OnHold;
        reload.OnEventRaised -= OnRoomReload;
        _respawnAction.action.performed -= OnRespawn;
        _respawnAction.action.canceled -= OnRespawn;
    }

    private void OnRespawn(InputAction.CallbackContext context)
    {
        if(_lockReload) return;
        if (context.phase == InputActionPhase.Performed)
        {
            _reloadData.show = true;
            _realoadHoldCoroutine = StartCoroutine(RespawnHold());
        }
        else if (context.phase == InputActionPhase.Canceled)
        {
            _reloadData.show = false;
            if(_realoadHoldCoroutine != null) StopCoroutine(_realoadHoldCoroutine);
        }
    }

    private IEnumerator RespawnHold()
    {
        _reloadProgress = 0f;
        float duration = 0f;
        while (_reloadProgress < 1f)
        {
            duration += Time.deltaTime;
            _reloadProgress = duration / _reloadHoldDuration;
            yield return null;
        }
        _lockReload = true;
        _reloadProgress = 1f;
        reloadRequest?.RaiseEvent(new ReloadRequestEvent(false), name);
        _reloadData.show = false;
    }

    private void OnRoomReload(ReloadEvent @event)
    {
        if(@event.LoadingState == LevelLoadingStates.LOADING_START) _lockReload = true;
        if(@event.LoadingState == LevelLoadingStates.LOADING_FINISHED ||
            @event.LoadingState == LevelLoadingStates.RELOAD_FINISHED)
            {
                _lockReload = false;
                _reloadProgress = 0f;
            }
        if(@event.LoadingState != LevelLoadingStates.LOADING_DATA_TRANSFER) return;
        if (holding)
        {
            grabbedObject.grabable.OnGrab(false, gameObject);
            grabbedObject.Refresh();
            holding = false;
        }
        interactable?.DisplayInfo(false);
        interactable = null;
    }

    private void OnHold(InputAction.CallbackContext context)
    {
        if ((!holding && grabbedObject.component == null) || (!grabbedObject.grabable?.CanGrab() ?? true)) return;
        if (!holding)
        {
            Grab();
        }
        else
        {
            Drop();
        }
    }

    private void Grab()
    {
        if(interactable != null) interactable.OnInteract(true);
        holding = !holding;
        try
        {
            grabbedObject.grabable.OnGrab(true, gameObject);
        }
        catch (Exception e)
        {
            holding = !holding;
            Logger.Log(this, name, "While calling OnGrab() on " + grabbedObject.component.name + "\n" + e.Message, LogType.EXCEPTION);
        }
    }

    private void Drop()
    {
        holding = !holding;
        grabbedObject.grabable.OnGrab(false, gameObject);
        grabbedObject.Refresh();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (!holding && interactable != null && interactable.CanInteract())
        {
            interactable?.OnInteract();
        }
    }

    /// <summary>
    /// Gets whether the player is currently holding an object.
    /// </summary>
    /// <returns><see langword="true"/> if the player is holding an object; otherwise, <see langword="false"/>.</returns>
    public bool GetHoldingState() => holding;
}
