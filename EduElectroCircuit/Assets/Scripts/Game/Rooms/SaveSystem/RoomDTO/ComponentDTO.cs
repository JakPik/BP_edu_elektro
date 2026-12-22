/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ComponentDTO
 */

using UnityEngine;

/// <summary>
/// Defines the base class for component data transfer objects,
/// providing methods for creating and resetting circuit components.
/// </summary>
[System.Serializable]
public abstract class ComponentDTO
{
    /// <summary>
    /// Name used to identify the circuit component.
    /// </summary>
    public string name;

    /// <summary>
    /// Position of the component relative to its parent transform.
    /// </summary>
    public Vector3 position;

    /// <summary>
    /// Gets an existing component or creates a new one using the stored data.
    /// </summary>
    /// <param name="componentsParent">Parent transform of the circuit components.</param>
    /// <returns>The existing or newly created component GameObject.</returns>
    public GameObject ToGameObject(Transform componentsParent)
    {
        GameObject obj = componentsParent.Find(name)?.gameObject;
        if (obj == null)
        {
            obj = CreateInstance(componentsParent);
        }
        else
        {
            ResetInstancePosition(obj, componentsParent);
            ResetComponent(obj);
        }
        return obj;
    }

    /// <summary>
    /// Creates a new instance of the specific circuit component.
    /// </summary>
    /// <param name="componentsParent">Parent transform of the circuit components.</param>
    /// <returns>The newly created component GameObject.</returns>
    protected abstract GameObject CreateInstance(Transform componentsParent);

    /// <summary>
    /// Creates a new circuit component instance of the specified type.
    /// </summary>
    /// <typeparam name="T">Type of circuit component to create.</typeparam>
    /// <param name="componentsParent">Parent transform of the circuit components.</param>
    /// <returns>The newly created component GameObject.</returns>
    protected GameObject CreateComponent<T>(Transform componentsParent) where T:CircuitComponent
    {
        Logger.Log(this, name, "Creating new " + typeof(T).Name +": " + name, LogType.INFO);

        GameObject resistorPrefab = Resources.Load<GameObject>("Prefabs/Components/" + typeof(T).Name);
        GameObject obj = Object.Instantiate(resistorPrefab, componentsParent.position + position, componentsParent.rotation, componentsParent);
        obj.name = name;
        return obj;
    }

    /// <summary>
    /// Resets the component-specific data of an existing component.
    /// </summary>
    /// <param name="obj">Component GameObject to reset.</param>
    protected abstract void ResetComponent(GameObject obj);

    /// <summary>
    /// Resets the position, rotation, and physics state of an existing component.
    /// </summary>
    /// <param name="obj">Component GameObject to reposition.</param>
    /// <param name="componentsParent">Parent transform used as the position and rotation reference.</param>
    protected void ResetInstancePosition(GameObject obj, Transform componentsParent)
    {
        Rigidbody rigidbody = obj.GetComponent<Rigidbody>();
        if (rigidbody == null)
        {
            Logger.Log(this, name, "Rigidbody component not found on " + obj.name, LogType.ERROR);
            return;
        }
        rigidbody.linearVelocity = Vector3.zero;
        rigidbody.angularVelocity = Vector3.zero;
        rigidbody.constraints = RigidbodyConstraints.None;
        obj.transform.position = position + componentsParent.position;
        obj.transform.rotation = componentsParent.rotation;
    }
}