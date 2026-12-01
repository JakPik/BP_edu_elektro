/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: IGrabable
 */

using UnityEngine;

public interface IGrabable
{
    public bool CanGrab();
    public void LockGrab(bool locked);
    public void OnGrab(bool grabbed, GameObject caller);
    public string GetGrabableLable();
}