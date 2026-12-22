/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DoorSingle
 */

using UnityEngine;
using System.Collections;

/// <summary>
/// Controls a single-panel door that opens by sliding vertically upwards
/// and closes by sliding downwards.
/// </summary>
public class DoorSingle : DoorControl
{
    [SerializeField] private GameObject _door;
    private float OPEN_HEIGHT = 3.0f;
    private float CLOSED_HEIGHT = 0.0f;

    /// <summary>
    /// Initializes the door's approach direction using its position
    /// relative to the entrance point.
    /// </summary>
    private void Start()
    {
         _forward =_door.transform.position - _enterPoint.transform.position;
    }
    public override IEnumerator OpenDoor()
    {
        _audioPlayer.PlaySound(_doorOpenKey);
        while (_door.transform.position.y < OPEN_HEIGHT)
        {
            _door.transform.localPosition += new Vector3(0.0f, _animSpeed * Time.deltaTime, 0.0f);
            yield return null;
        }
        _door.transform.localPosition = new Vector3(0.0f, OPEN_HEIGHT, 0.0f);
        _curCoroutine = null;
    }

    public override IEnumerator CloseDoor()
    {
        if(_door.transform.position.y > CLOSED_HEIGHT) _audioPlayer.PlaySound(_doorCloseKey);
        while (_door.transform.position.y > CLOSED_HEIGHT)
        {
            _door.transform.localPosition += new Vector3(0.0f, -_animSpeed * Time.deltaTime, 0.0f);
            yield return null;
        }
        _door.transform.localPosition = new Vector3(0.0f, CLOSED_HEIGHT, 0.0f);
        _curCoroutine = null;
    }
}
