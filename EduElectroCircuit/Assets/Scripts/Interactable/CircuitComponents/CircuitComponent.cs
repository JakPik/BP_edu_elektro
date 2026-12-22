/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: CircuitComponent
 */

using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Defines the base class for interactive circuit components, providing
/// common functionality for grabbing, connecting, positioning, and interacting
/// with components in the circuit.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public abstract class CircuitComponent : MonoBehaviour, IGrabbable, IInteractable
{
    [SerializeField] protected Coroutine curCoroutine;
    [SerializeField] protected float animationSpeed;
    [SerializeField] protected Rigidbody rb;
    [SerializeField] protected INodeInteraction nodeInteraction;
    [SerializeField] private bool canGrab;
    protected bool isConnected = false;
    private bool _isGrabbed = false;

    protected Vector3 savedPosition;
    protected Quaternion savedRotation;
    protected INodeInteraction savedNodeInteraction;
    private bool _permanentlyLockedToNode;
    [SerializeField] protected ComponentPropertyPanel _componentPropertyPanel;

    [Header("Audio refferences")]
    [SerializeField] protected AudioPlayer _audioPlayer;
    [SerializeField] private string _nodeConectionKey;

    /// <summary>
    /// Sends the component to the specified node, connecting or disconnecting it.
    /// </summary>
    /// <param name="node">Node interaction to notify.</param>
    /// <param name="placed">Indicates whether the component should be connected.</param>
    protected void SendData(INodeInteraction node, bool placed = true)
    {
        node?.LinkCircuitComponent(placed, this.gameObject);
    }

    /// <summary>
    /// Updates the component according to the supplied electrical values and control state.
    /// Can be overridden by derived components to implement component-specific behavior.
    /// </summary>
    /// <param name="controlState">Current control state of the component.</param>
    /// <param name="voltage">Voltage applied to the component.</param>
    /// <param name="current">Current flowing through the component.</param>
    /// <param name="R">Resistance associated with the component.</param>
    /// <param name="isDC">Indicates whether the circuit uses a DC signal.</param>
    public virtual void SetData(ComponentControlState controlState, ComplexFloat voltage, ComplexFloat current, ComplexFloat R, bool isDC) { return; }
    
    /// <summary>
    /// Gets the data associated with this circuit component.
    /// </summary>
    /// <returns>Component data containing the component's properties.</returns>
    public abstract ComponentData GetComponentData();

    /// <summary>
    /// Calculates the target rotation required to align the component with a target transform.
    /// </summary>
    /// <param name="local">Transform of the component being aligned.</param>
    /// <param name="target">Transform defining the target orientation.</param>
    /// <returns>The calculated target rotation.</returns>
    private Quaternion FindTargetRotation(Transform local, Transform target)
    {
        float angle = Vector3.SignedAngle(target.forward, local.forward, target.up);

        angle = Math.Abs(angle) > 90f ? 180 * Math.Sign(angle) : 0;

        Quaternion baseRot = Quaternion.LookRotation(target.forward);
        Quaternion finalRot = baseRot * Quaternion.AngleAxis(angle, Vector3.up);
        return finalRot;
    }

    /// <summary>
    /// Animates the component towards the specified position and aligns it with the target transform.
    /// Marks the component as connected when the animation finishes.
    /// </summary>
    /// <param name="targetPosition">Target world position of the component.</param>
    /// <param name="targetTransform">Transform defining the target orientation.</param>
    /// <returns>An enumerator for executing the animation as a coroutine.</returns>
    private IEnumerator AnimateNewPosition(Vector3 targetPosition, Transform targetTransform)
    {
        Logger.Log(this, "INTERACTION", "Animating from " + transform.position + " animating to " + targetPosition, LogType.INFO);
        
        yield return AnimatingPosition(
            transform.rotation,
            FindTargetRotation(transform, targetTransform),
            targetPosition,
            Vector3.Distance(transform.position, targetPosition));
        
        isConnected = true;
        _audioPlayer.PlaySound(_nodeConectionKey);
    }

    private IEnumerator AnimatingPosition(Quaternion startRot, Quaternion targetRot, Vector3 targetPosition, float totalDistance)
    {
        Rigidbody rigidBody = GetComponent<Rigidbody>();
        float step;
        float traveled = 0f;
        while (transform.position != targetPosition)
        {
            step = Time.deltaTime * animationSpeed;
            rigidBody.transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);

            traveled += step;

            float t = totalDistance > 0f ? traveled / totalDistance : 1f;
            t = Mathf.Clamp01(t);

            rigidBody.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }

        rigidBody.transform.position = targetPosition;
    }

    /// <summary>
    /// Stops any current animation and starts moving the component towards the specified target.
    /// Freezes the component's rigidbody during the animation.
    /// </summary>
    /// <param name="targetPos">Target world position of the component.</param>
    /// <param name="targetTransfrom">Transform defining the target orientation.</param>
    private void CanAnimate(Vector3 targetPos, Transform targetTransfrom)
    {
        if (curCoroutine != null) StopCoroutine(curCoroutine);

        rb.constraints = RigidbodyConstraints.FreezeAll;
        curCoroutine = StartCoroutine(AnimateNewPosition(targetPos, targetTransfrom));
    }

    /// <summary>
    /// Forces a permanent connection between this component and the specified node.
    /// </summary>
    /// <param name="targetPos">Target world position of the component.</param>
    /// <param name="targetTransfrom">Transform defining the target orientation.</param>
    /// <param name="nodeInteraction">Node to which the component will be connected.</param>
    public void ForcePermanentNodeConnection(Vector3 targetPos, Transform targetTransfrom, INodeInteraction nodeInteraction)
    {
        _permanentlyLockedToNode = true;
        CanAnimate(targetPos, targetTransfrom);
        this.nodeInteraction = nodeInteraction;
    }

    private INodeInteraction GetIsConnected() => (nodeInteraction == null || !isConnected)? null : nodeInteraction;

    private void SetGrabbedState(Rigidbody rb, GameObject caller)
    {
        if(curCoroutine != null)
        {
            StopCoroutine(curCoroutine);
            curCoroutine = null;
        }
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.excludeLayers = 1 << caller.layer;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = false;
    }

    private void SetReleasedState(Rigidbody rb)
    {
        rb.interpolation = RigidbodyInterpolation.None;
        rb.excludeLayers = LayerMask.GetMask("Nothing");
        rb.constraints = RigidbodyConstraints.None;
        rb.useGravity = true;
    }

    #region IGrabable

    public bool CanGrab() => !_permanentlyLockedToNode && canGrab;

    public void LockGrab(bool locked) => canGrab = !locked;

    public void OnGrab(bool grabbed, GameObject caller)
    {
        rb.angularVelocity = Vector3.zero;
        _isGrabbed = grabbed;
        if (grabbed)
        {
            SetGrabbedState(rb, caller);
            if(isConnected)
            {
                _audioPlayer.PlaySound(_nodeConectionKey);
                isConnected = false;
                SendData(nodeInteraction, false);
            }
        }
        else
        {
            SetReleasedState(rb);
            if(!CanConnectToNode()) return;

            Logger.Log(this, "COMPONENT", "Animating new position", LogType.INFO);
            SendData(nodeInteraction);
            var (targetPos, targetTransfrom) = nodeInteraction.GetTransform();
            CanAnimate(targetPos, targetTransfrom);
        }
    }
    public string GetGrabbableLable()
    {
        return CanConnectToNode()? "Připojit k desce": (_isGrabbed? "Pustit" : "Uchopit");
    }

    /// <summary>
    /// Determines whether this component can connect to the currently detected node.
    /// </summary>
    /// <returns><see langword="true"/> if the connection is allowed; otherwise, <see langword="false"/>.</returns>
    
    #endregion

    public abstract bool CanConnectToNode();

    /// <summary>
    /// Saves the component's current position, rotation, and connection state.
    /// </summary>
    public void SaveCurrentState()
    {
        savedPosition = transform.localPosition;
        savedRotation = transform.localRotation;
        Debug.Log(nodeInteraction);
        savedNodeInteraction = GetIsConnected();
        Debug.Log(savedNodeInteraction);
    }

    /// <summary>
    /// Restores the component's previously saved position, rotation, and connection state.
    /// </summary>
    public void ReloadComponentState()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.localPosition = savedPosition;
        transform.localRotation = savedRotation;
        if(_permanentlyLockedToNode) return;
        if(savedNodeInteraction != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeAll;
            LockGrab(true);
            InitConnection(savedNodeInteraction);
            nodeInteraction = savedNodeInteraction;
            isConnected = true;
        }
        else
        {
            rb.constraints = RigidbodyConstraints.None;
            LockGrab(false);
            nodeInteraction = null;
            isConnected = false;
        }
    }

    private void InitConnection(INodeInteraction node)
    {
        SendData(node);
    }

    #region IInteractable
    public void OnInteract(bool resetInteraction = false)
    {
        if(resetInteraction)
        {
            _componentPropertyPanel.ResetInteraction();
        }
        else
        {
            _componentPropertyPanel.Interact();
        }
    }

    public virtual bool CanInteract() => true;

    public void DisplayInfo(bool display, RaycastHit hit = default)
    {  
    }

    public string GetInteractionLabel() => _componentPropertyPanel.Visible ? "Skrýt informace" : "Zobrazit informace";
    #endregion

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out INodeInteraction nodeInteraction))
        {
            Logger.Log(this, "COMPONENT", "Found Interaction Node: " + other.name, LogType.INFO);
            this.nodeInteraction = nodeInteraction;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out INodeInteraction _))
        {
            this.nodeInteraction = null;
            Logger.Log(this, "COMPONENT", "Pending Coroutine remove", LogType.INFO);
        }
    }
}