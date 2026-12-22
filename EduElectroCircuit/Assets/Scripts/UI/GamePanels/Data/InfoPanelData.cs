/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: InfoPanelData
 */

using System;
using UnityEngine;

/// <summary>
/// Stores the content and visual configuration of an information panel,
/// including its text, label styles, and image.
/// </summary>
[Serializable]
public struct InfoPanelData
{
    /// <summary>
    /// The text displayed in the upper section of the panel.
    /// </summary>
    [TextArea(3, 6)]
    public string textTop;

    /// <summary>
    /// The visual style applied to the upper text label.
    /// </summary>
    public LabelStyles topLabelStyle;

    /// <summary>
    /// The image displayed in the information panel.
    /// </summary>
    public Texture2D panelImage;

    /// <summary>
    /// The text displayed in the lower section of the panel.
    /// </summary>
    [TextArea(3, 6)]
    public string textBottom;

    /// <summary>
    /// The visual style applied to the lower text label.
    /// </summary>
    public LabelStyles bottomLabelStyle;
}