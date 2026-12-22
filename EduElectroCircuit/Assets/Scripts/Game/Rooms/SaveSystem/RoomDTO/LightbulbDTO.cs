/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LightbulbDTO
 */

using UnityEngine;

/// <summary>
/// Stores lightbulb data in a serializable format for saving and loading circuit components.
/// </summary>
[System.Serializable]
public class LightbulbDTO: ComponentDTO
{
    /// <summary>
    /// Data describing the lightbulb's properties.
    /// </summary>
    public LightbulbData lightbulbData;

    /// <summary>
    /// Creates a serializable lightbulb data object from the specified lightbulb.
    /// </summary>
    /// <param name="lightbulb">Lightbulb data to serialize.</param>
    public LightbulbDTO(Lightbulb lightbulb)
    {
        name = lightbulb.transform.name;
        position = lightbulb.transform.localPosition;
        lightbulbData = (LightbulbData)lightbulb.GetComponentData();
    }

    protected override GameObject CreateInstance(Transform componentsParent)
    {
        GameObject obj = CreateComponent<Lightbulb>(componentsParent);
        ResetComponent(obj);
        return obj;
    }

    protected override void ResetComponent(GameObject obj)
    {
        Lightbulb lightbulbComponent = obj.GetComponent<Lightbulb>();
        lightbulbComponent.LoadLightbulb(lightbulbData);
    }
}