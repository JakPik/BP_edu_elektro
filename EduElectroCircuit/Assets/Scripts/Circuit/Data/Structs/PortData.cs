/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: PortData
 */

using UnityEngine;

/// <summary>
/// Stores positional and directional information about a port.
/// </summary>
public struct PortData
{
    /// <summary>
    /// Gets or sets the normalized direction of the port in world space.
    /// </summary>
    public Vector3 portDirection;

    /// <summary>
    /// Gets or sets the position of the port in world space.
    /// </summary>
    public Vector3 portPosition;

    /// <summary>
    /// Gets or sets the position of the port in local space, if available.
    /// </summary>
    public Vector3? portLocalPosition;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortData"/> struct.
    /// </summary>
    /// <param name="portDirection">The normalized direction of the port in world space.</param>
    /// <param name="portPosition">The position of the port in world space.</param>
    /// <param name="portLocalPosition">The position of the port in local space.</param>
    public PortData(Vector3 portDirection, Vector3 portPosition, Vector3? portLocalPosition)
    {
        this.portDirection = portDirection;
        this.portPosition = portPosition;
        this.portLocalPosition = portLocalPosition;
    }
}