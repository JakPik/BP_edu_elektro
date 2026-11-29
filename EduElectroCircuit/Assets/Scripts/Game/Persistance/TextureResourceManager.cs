using UnityEngine;
using System.IO;

public static class TextureResourceManager
{
    public static Texture2D LoadTextureResource(string path)
    {
        return Resources.Load<Texture2D>(path);
    }
}