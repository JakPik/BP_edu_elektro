/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: GrabbedObject
 */

using System;
using UnityEngine;

/// <summary>
/// Stores references to a grabbed object and its associated components.
/// </summary>
[Serializable]
public struct GrabbedObject
{
    /// <summary>
    /// Gets or sets the grabbed GameObject.
    /// </summary>
    public GameObject component;

    /// <summary>
    /// Gets or sets the grabbed object's Rigidbody.
    /// </summary>
    public Rigidbody object_rb;

    /// <summary>
    /// Gets or sets a reference to the object's IGrabbable implementation.
    /// </summary>
    public IGrabbable grabable;

    /// <summary>
    /// Gets or sets the object's CircuitComponent, if present.
    /// </summary>
    public CircuitComponent circuitComponent;

    /// <summary>
    /// Clears all stored object and component references.
    /// </summary>
    public void Refresh()
    {
        component = null;
        grabable = null;
        object_rb = null;
        circuitComponent = null;
    }
}