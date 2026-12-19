/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: TextureResourceManager
 */

using UnityEngine;

public static class TextureResourceManager
{
    public static Texture2D LoadTextureResource(string path)
    {
        return Resources.Load<Texture2D>(path);
    }
}