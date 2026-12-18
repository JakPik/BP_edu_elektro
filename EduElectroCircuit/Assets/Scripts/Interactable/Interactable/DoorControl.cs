/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DoorControl
 */

using UnityEngine;
using System.Collections;

public abstract class DoorControl : ColliderDrawUtil
{
    [SerializeField] protected GameObject _enterPoint;
    [SerializeField] protected OcclusionPortal _portal;
    [SerializeField] protected float _animSpeed;
    [SerializeField] private bool _twoWay = false;
    [SerializeField] private bool _locked = false;
    [Tooltip("Determins if components can be carried through the door. True => can be carried, Flase => can not be carried.")]
    [SerializeField] private bool _transportComponents = true;
    [SerializeField] private GenericEventChannel<NodeValidationEvent> _nodeValidation;
    [Header("Audio refferences")]
    [SerializeField] protected AudioPlayer _audioPlayer;
    [SerializeField] protected string _doorOpenKey;
    [SerializeField] protected string _doorCloseKey;
    [SerializeField] protected string _doorLockKey;
    [SerializeField] protected string _doorErrorKey;
    protected Coroutine _curCoroutine = null;
    protected Vector3 _forward;
    private PlayerInteractionControl _playerInteraction = null;
    private int _numberOfComponents = 0;

    void Awake()
    {
        _portal.open = !_locked;
    }


    private void OnEnable()
    {
        if (_nodeValidation == null)
        {
            Logger.Log(this, "DOOR", "nodeValidation is null", LogType.WARNING);
            return;
        }
        _nodeValidation.OnEventRaised += LockState;
        
    }

    private void OnDisable()
    {
        if (_nodeValidation == null) return;
        _nodeValidation.OnEventRaised -= LockState;
    }

    public void LockState(NodeValidationEvent @event)
    {
        if(_locked == @event.Valid) _audioPlayer.PlaySound(_doorLockKey);
        _locked = !@event.Valid;
        
        StartAnimation(LockStateChange());
    }

    private IEnumerator LockStateChange()
    {
        if(_locked)
        {
            yield return CloseDoor();
            _portal.open = false;
        }
        else
        {
            _portal.open = true;
            if(_playerInteraction == null)
            {
                _curCoroutine = null;
                yield break;
            }

            if(!_transportComponents && (_numberOfComponents > 0 || _playerInteraction.GetHoldingState()))
            {
                _curCoroutine = null;
                yield break;
            }
            
            yield return OpenDoor();
        }
    }

    private void StartAnimation(IEnumerator coroutine)
    {
        if (_curCoroutine != null) StopCoroutine(_curCoroutine);
        _curCoroutine = StartCoroutine(coroutine);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out CircuitComponent _) && !_transportComponents)
        {
            if(!_locked) _audioPlayer.PlaySound(_doorErrorKey);
            _numberOfComponents++;
            StartAnimation(CloseDoor());
            return;
        }
        if(!other.CompareTag("Player")) return;
        if(other.TryGetComponent(out PlayerInteractionControl playerInteractionControl))
        {
            _playerInteraction = playerInteractionControl;
            if(_locked)
            {
                StartAnimation(CloseDoor());
                return;
            }
            if(!_transportComponents && _numberOfComponents > 0 /*|| _locked*/) {
                _audioPlayer.PlaySound(_doorErrorKey);
                StartAnimation(CloseDoor());
                return;
            }
            Vector3 position = this.transform.position - other.transform.position;
            if (!_twoWay && Vector3.Dot(position, _forward) < 0) return;

            StartAnimation(OpenDoor());
        }        
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out CircuitComponent _))
        {
            _numberOfComponents--;
            if(_numberOfComponents == 0 && _playerInteraction != null && !_locked) StartAnimation(OpenDoor());
            return;
        }
        if(!other.CompareTag("Player")) return;
        _playerInteraction = null;
        StartAnimation(CloseDoor());
    }

    public abstract IEnumerator OpenDoor();

    public abstract  IEnumerator CloseDoor();
}
