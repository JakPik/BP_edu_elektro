/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: INodeInteraction
 */

using UnityEngine;

/// <summary>
/// Defines the contract for interacting with a node.
/// </summary>
public interface INodeInteraction
{
    /// <summary>
    /// Gets the node's anchor position and transform.
    /// </summary>
    /// <returns>
    /// A tuple containing the anchor position for attaching an object
    /// and the node's transform.
    /// </returns>
    public (Vector3 AnchorPosition, Transform NodeTransform) GetTransform();

    /// <summary>
    /// Connects or disconnects a circuit component from the node.
    /// </summary>
    /// <param name="connected">
    /// Indicates whether the component should be connected to the node.
    /// </param>
    /// <param name="circuitComponent">
    /// The GameObject representing the circuit component.
    /// </param>
    public void LinkCircuitComponent(bool connected, GameObject circuitComponent);

    /// <summary>
    /// Determines whether a component can connect to the node.
    /// </summary>
    /// <param name="type">
    /// The type of component to check for connection eligibility.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the component can connect; otherwise, <see langword="false"/>.
    /// </returns>
    public bool CanConnect(ComponentType type);

    /// <summary>
    /// Determines whether a component can be grabbed from the node.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if a component can be grabbed; otherwise, <see langword="false"/>.
    /// </returns>
    public bool CanGrab();
}