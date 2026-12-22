/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DoorSegmented
 */

using UnityEngine;
using System.Collections;

/// <summary>
/// Controls a segmented door consisting of two panels that slide
/// in opposite directions when opening and move towards each other when closing.
/// </summary>
public class DoorSegmented : DoorControl
{
    [SerializeField] private GameObject _doorL;
    [SerializeField] private GameObject _doorR;

    protected float CLOSED_OFFSET = 0;
    protected float OPEN_OFFSET = 1.2f;

    public override IEnumerator OpenDoor()
    {
        _audioPlayer.PlaySound(_doorOpenKey);

        while (_doorR.transform.localPosition.x < OPEN_OFFSET)
        {
            float anim = _animSpeed * Time.deltaTime;
            _doorL.transform.localPosition -= new Vector3(anim, 0.0f, 0.0f);
            _doorR.transform.localPosition += new Vector3(anim, 0.0f, 0.0f);

            yield return null;
        }
        _doorL.transform.localPosition = new Vector3(-OPEN_OFFSET, _doorL.transform.localPosition.y, _doorL.transform.localPosition.z);
        _doorR.transform.localPosition = new Vector3(OPEN_OFFSET, _doorR.transform.localPosition.y, _doorR.transform.localPosition.z);
        _curCoroutine = null;
    }

    public override IEnumerator CloseDoor()
    {
        if(_doorR.transform.localPosition.x > CLOSED_OFFSET) _audioPlayer.PlaySound(_doorCloseKey);
        while (_doorR.transform.localPosition.x > CLOSED_OFFSET)
        {
            float anim = _animSpeed * Time.deltaTime;
            _doorL.transform.localPosition += new Vector3(anim, 0.0f, 0.0f);
            _doorR.transform.localPosition -= new Vector3(anim, 0.0f, 0.0f);
            yield return null;
        }
        _doorL.transform.localPosition = new Vector3(CLOSED_OFFSET, _doorL.transform.localPosition.y, _doorL.transform.localPosition.z);
        _doorR.transform.localPosition = new Vector3(CLOSED_OFFSET, _doorR.transform.localPosition.y, _doorR.transform.localPosition.z);
        _curCoroutine = null;
    }
}
