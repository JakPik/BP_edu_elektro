/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ColliderDrawUtil
 */

using UnityEngine;

/// <summary>
/// Provides common collider data and Scene view gizmo visualization
/// for objects with different trigger types.
/// </summary>
public class ColliderDrawUtil : MonoBehaviour
{
    [SerializeField] protected Collider objectCollider;
    [SerializeField] protected TriggerType triggerType;
    [SerializeField] protected Vector3 boundsSize = new Vector3(1, 1, 1);
    [SerializeField] protected Vector3 boundsCenter = Vector3.zero;

    /// <summary>
    /// Draws the trigger gizmo using the collider's bounds when an enabled collider is assigned.
    /// Otherwise, uses the manually configured bounds.
    /// </summary>
    protected virtual void OnDrawGizmos()
    {
        if (objectCollider != null && objectCollider.enabled)
        {
            boundsSize = objectCollider.bounds.size;
            boundsCenter = objectCollider.bounds.center;
        }
        TriggerDrawTool.DrawTriggerGizmos(triggerType, boundsCenter, boundsSize);
    }
}