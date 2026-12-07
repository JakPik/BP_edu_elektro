using System;
using UnityEngine;

[Serializable]
public struct InfoPanelData
{
    [TextArea(3, 6)]
    public string textTop;
    public LabelStyles topLabelStyle;
    public Texture2D panelImage;

    [TextArea(3, 6)]
    public string textBottom;
    public LabelStyles bottomLabelStyle;
}