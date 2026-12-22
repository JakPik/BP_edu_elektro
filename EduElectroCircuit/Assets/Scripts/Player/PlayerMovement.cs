/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: PlayerMovement
 */

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player movement, sprinting, jumping, ground detection, and movement audio.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CameraControl cameraControl;
    #region Variables
    [Header("Player control variables")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float _sprintSpeed;
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _jumpCooldown;

    [SerializeField] private float drag = 4f;

    [Tooltip("Sets camera sensitivity")]

    [Space(10)]
    [Header("Refferences")]
    [SerializeField] private Rigidbody rb;

    [SerializeField] private InputActionAsset actionMap;

    [Header("Audio refferences")]
    [SerializeField] protected AudioPlayer _audioPlayer;
    [SerializeField] protected string _walkKey;


    [Header("Player actions")]
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _sprintAction;
    [SerializeField] private InputActionReference _jumpAction;
    

    [Header("Event Channels")]
    [SerializeField] private GenericEventChannel<ReloadEvent> reload;

    private Vector2 _moveDirection;
    private float _speedCorrection = 10f;
    private bool _sprinting = false;

    #region Cinematic Movement Variables
    private float _verticalChange = 0f;
    private float _curMoveSpeed;

    private InputActionMap _gameplayMap;
    private InputActionMap _cinematicMap;

    private CapsuleCollider _capsule;
    private int _groundMask;
    private bool _grounded;
    private bool _jumpPressed;
    private Vector3 _capsuleCenterOffset;
    private Coroutine _activeJumpCooldown;

    #endregion
    #endregion

    /// <summary>
    /// Initializes component references, layer masks, camera shake, and input action maps.
    /// </summary>
    private void Awake()
    {
        _capsule = GetComponent<CapsuleCollider>();
        int excludedLayers = LayerMask.GetMask("Walls", "Door", "Pillar");
        _groundMask = ~excludedLayers;
        _capsuleCenterOffset = Vector3.down * (_capsule.height * 0.5f - _capsule.radius);
        cameraControl.InitHandShake(this.gameObject);
        _gameplayMap = actionMap.FindActionMap("Gameplay");
        _cinematicMap = actionMap.FindActionMap("GameplayCinematic");
    }

    /// <summary>
    /// Updates player movement and processes jump input each frame.
    /// </summary>
    private void Update()
    {
        UpdatePlayerMovement();
        JumpUpdate();
    }

    /// <summary>
    /// Performs ground detection using a downward raycast from the player's capsule.
    /// </summary>
    private void FixedUpdate()
    {
        Vector3 origin = transform.TransformPoint(_capsule.center);
        origin += _capsuleCenterOffset;

        _grounded = Physics.Raycast(
            origin,
            Vector3.down,
            _capsule.radius * 1.1f,
            _groundMask,
            QueryTriggerInteraction.Ignore
        );
    }

    /// <summary>
    /// Calculates and applies camera-relative movement, handles speed limits,
    /// and manages movement audio.
    /// </summary>
    private void UpdatePlayerMovement()
    {
        _curMoveSpeed = _sprinting ? _sprintSpeed : moveSpeed;
        float speed = _speedCorrection * _curMoveSpeed * Time.deltaTime;
        Transform movementTransform = cameraControl.GetOrientation();
        Vector3 move = movementTransform.transform.forward * _moveDirection.y + movementTransform.transform.right * _moveDirection.x;
        move = move.normalized * speed;
        float y_velocity = rb.linearVelocity.y;
        rb.linearVelocity += new Vector3(move.x, 0f, move.z);
        if(rb.linearVelocity.magnitude > 0 && _grounded) _audioPlayer.PlaySound(_walkKey);
        else if(!_grounded) _audioPlayer.StopSound();

        if (rb.linearVelocity.magnitude > _curMoveSpeed)
        {
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, _curMoveSpeed);
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, y_velocity, rb.linearVelocity.z);
        }

        if (move.magnitude == 0)
        {
            MoveDrag();
            _audioPlayer.StopSound();
        }
    }

    private void MoveDrag()
    {
        float velocityX = rb.linearVelocity.x * Time.deltaTime * drag;
        float velocityZ = rb.linearVelocity.z * Time.deltaTime * drag;

        Vector3 vector = rb.linearVelocity;
        vector.x -= velocityX;
        vector.z -= velocityZ;

        rb.linearVelocity = vector;
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _moveAction.action.performed += OnMoveInput;
        _moveAction.action.canceled += OnMoveInput;
        _jumpAction.action.performed += OnJump;
        _jumpAction.action.canceled += OnJump;
        _sprintAction.action.performed += OnSprint;
        _sprintAction.action.canceled += OnSprint;

        _curMoveSpeed = moveSpeed;
        
        reload.OnEventRaised += OnRoomReload;
    }

    private void OnDisable()
    {
        _moveAction.action.performed -= OnMoveInput;
        _moveAction.action.canceled -= OnMoveInput;
        
        reload.OnEventRaised -= OnRoomReload;

        _jumpAction.action.performed -= OnJump;
        _jumpAction.action.canceled -= OnJump;
        _sprintAction.action.performed -= OnSprint;
        _sprintAction.action.canceled -= OnSprint;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
        {
            _jumpPressed = true;
        }
        else if (context.phase == InputActionPhase.Canceled)
        {
            _jumpPressed = false;
        }
    }

    /// <summary>
    /// Processes jump requests when the player is grounded and the jump cooldown has elapsed.
    /// </summary>
    private void JumpUpdate()
    {
        if(!_jumpPressed) return;
        if(_activeJumpCooldown != null) return;
        if(_grounded)
        {
            rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
            _activeJumpCooldown = StartCoroutine(JumpCooldown());
        }
    }

    /// <summary>
    /// Waits for the configured jump cooldown before allowing another jump.
    /// </summary>
    /// <returns>An enumerator for the jump cooldown coroutine.</returns>
    private IEnumerator JumpCooldown()
    {
        yield return new WaitForSeconds(_jumpCooldown);
        _activeJumpCooldown = null;
    }

    private void OnSprint(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
        {
            _sprinting = true;
        }
        else if (context.phase == InputActionPhase.Canceled)
        {
            _sprinting = false;
        }
    }

    /// <summary>
    /// Handles room reload events by moving the player to the specified spawn transform
    /// and resetting its velocity.
    /// </summary>
    /// <param name="event">The reload event containing the spawn transform and loading state.</param>
    private void OnRoomReload(ReloadEvent @event)
    {
        if(@event.LoadingState == LevelLoadingStates.LOADING_DATA_TRANSFER)
        {
            rb.position = @event.SpawnTransform.position;
            rb.rotation = @event.SpawnTransform.rotation;
            rb.linearVelocity = Vector3.zero;
        }
    }

    private void OnMoveInput(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
        {
            _moveDirection = context.ReadValue<Vector2>();
        }
        else if (context.phase == InputActionPhase.Canceled)
        {
            _moveDirection = Vector2.zero;
        }

    }
}
